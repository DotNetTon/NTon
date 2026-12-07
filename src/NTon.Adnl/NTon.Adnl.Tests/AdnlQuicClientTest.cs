using System.Net;
using Moq;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Quic;
using NTon.Adnl.Connections.Quic.Interop;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Utils;

namespace NTon.Adnl.Tests;

public class AdnlQuicClientTest : IDisposable
{
    private static readonly PubED25519 _publicKey = new() { Key = Hash.CreateRandom() };
    private static readonly IPEndPoint _remoteEndPoint = new(IPAddress.Any, 0);
    private readonly Mock<IMsQuicConnection> _quicConnection = new();
    private readonly Mock<IMsQuicStream> _quicStream = new();
    private readonly Mock<AdnlQuicClient> _client;
    public AdnlQuicClientTest()
    {
        _quicConnection.SetupGet(x => x.IsConnected).Returns(true);
        _quicConnection.SetupGet(x => x.Incoming).Returns(true);
        _quicConnection.SetupGet(x => x.PublicKey).Returns(_publicKey.ToNativePublicKey());
        _quicConnection.SetupGet(x => x.RemoteEndPoint).Returns(_remoteEndPoint);
        _quicConnection.Setup(x => x.OpenStream()).Returns(_quicStream.Object);
        _client = new(_quicConnection.Object, null!) { CallBase = true };

        Assert.True(_client.Object.IsConnected);
        Assert.Equal(AdnlClientType.Incoming, _client.Object.Type);
        Assert.Equal(_publicKey, _client.Object.PublicKey);
        Assert.Equal(_remoteEndPoint, _client.Object.RemoteEndPoint);

        _quicConnection.VerifyGet(x => x.IsConnected);
        _quicConnection.VerifyGet(x => x.RemoteEndPoint);
        _quicConnection.VerifyGet(x => x.Incoming);
        _quicConnection.VerifyGet(x => x.PublicKey);
        _quicConnection.VerifyNoOtherCalls();
        _quicConnection.Invocations.Clear();
    }

    [Fact]
    public async Task Execute()
    {
        TcpPing requestData = new();
        TcpPong answerData = new();
        QuicQuery quicQuery = new() { Data = new(requestData) };
        QuicAnswer quicAnswer = new() { Data = new(answerData) };

        _quicStream
            .Setup(x => x.Receive(It.IsAny<CancellationToken>()))
            .ReturnsAsync(quicAnswer.ToBytes(true));

        TcpPong queryResult = await _client.Object.ExecuteQuery<TcpPong>(
            requestData,
            TestContext.Current.CancellationToken
        );

        Assert.Equal(answerData, queryResult);
        AssertExecute(quicQuery.ToBytes(true));
    }

    [Theory]
    [InlineData("01020304", 0xDEA3FBB2)] // wrong QuicAnswer opcode
    [InlineData("B2FBA3DE0401020304", 0xDC69FB03)] // wrong TcpPong opcode
    public async Task InvalidAnswer(string answer, uint expectedOpCode)
    {
        TcpPing requestData = new();
        QuicQuery quicQuery = new() { Data = new(requestData) };

        _quicStream
            .Setup(x => x.Receive(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Convert.FromHexString(answer));

        TLReaderException ex = await Assert.ThrowsAsync<TLReaderException>(() => _client.Object.ExecuteQuery<TcpPong>(
            requestData,
            TestContext.Current.CancellationToken
        ));

        Assert.StartsWith($"Invalid prefix: 0x{expectedOpCode.ToHex()} expected", ex.Message);
        AssertExecute(quicQuery.ToBytes(true));
    }

    [Fact]
    public async Task CancelExecute()
    {
        TcpPing requestData = new();
        QuicQuery quicQuery = new() { Data = new(requestData) };

        _quicStream
            .Setup(x => x.Receive(It.IsAny<CancellationToken>()))
            .Returns<CancellationToken>(async c =>
            {
                await Task.Delay(2000, c).ConfigureAwait(false);

                return ReadOnlyMemory<byte>.Empty;
            });

        using CancellationTokenSource cts = new();
        Task<TcpPong> queryTask = _client.Object.ExecuteQuery<TcpPong>(requestData, cts.Token);

        await cts.CancelAsync();
        await Assert.ThrowsAsync<TaskCanceledException>(() => queryTask);

        _quicStream.Verify(x => x.Abort());
        AssertExecute(quicQuery.ToBytes(true));
    }

    [Fact]
    public async Task CancelBeforeExecute()
    {
        TcpPing requestData = new();
        QuicQuery quicQuery = new() { Data = new(requestData) };

        _quicStream
            .Setup(x => x.Receive(It.IsAny<CancellationToken>()))
            .Returns<CancellationToken>(c =>
            {
                c.ThrowIfCancellationRequested();

                return ValueTask.FromResult(ReadOnlyMemory<byte>.Empty);
            });

        using CancellationTokenSource cts = new();

        await cts.CancelAsync();
        await Assert.ThrowsAsync<OperationCanceledException>(
            () => _client.Object.ExecuteQuery<TcpPong>(requestData, cts.Token)
        );

        _quicStream.Verify(x => x.Abort());
        AssertExecute(quicQuery.ToBytes(true));
    }
    private void AssertExecute(IEnumerable<byte> quicQueryBytes)
    {
        _quicConnection.Verify(x => x.OpenStream(default));
        _quicStream.Verify(x => x.Send(
            It.Is<ReadOnlyMemory<byte>>(
                b => quicQueryBytes.SequenceEqual(b.ToArray())
            ),
            QuicSendFlags.Start | QuicSendFlags.Fin,
            It.IsAny<CancellationToken>()
        ));
        _quicStream.Verify(x => x.Receive(It.IsAny<CancellationToken>()));
        _quicStream.Verify(x => x.Dispose());
    }
    public void Dispose()
    {
        _quicConnection.VerifyNoOtherCalls();
        _quicStream.VerifyNoOtherCalls();
        _client.VerifyNoOtherCalls();
        GC.SuppressFinalize(this);
    }
}