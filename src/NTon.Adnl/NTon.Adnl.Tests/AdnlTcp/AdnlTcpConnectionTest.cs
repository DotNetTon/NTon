using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using NTon.Adnl.Connections.Tcp;
using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests.AdnlTcp;

public class AdnlTcpConnectionTest : IDisposable
{
    private static readonly AdnlEd25519KeyPair ServerKeyPair = new(
        Convert.FromHexString("B38078AAB7EF586076B54FCC3215BE0CFE57B228D0A7219CA7F43CAA94702004")
    );
    private static readonly AdnlEd25519KeyPair ClientKeyPair = new(
        Convert.FromHexString("2CCECA744213380D7B901582F4E46268092F8D5CCB1076134D76036AE8801C18")
    );
    private static readonly byte[] RandomBytes = Convert.FromHexString(
        "7E7FD52ABAF99402F585DD9C61D5EBD45B16494F65F6B1FE0C75BF6CF7376537" +
        "2268D1542EBA2C1C45F16F44C56B13EE28E783B0C87F92F763CEDFCEE8F09B2C" +
        "E33C9FAE38180270FEE88AB29A1E5C766B095E017CE4456EB58DFC460CE05D82" +
        "E1A758A392AC1E480C47F39E742177CB52E629A2DA31AA489968B68491504FB4" +
        "3D6EA069A44A369AC8E1B28E7748A671BD5652873ECA66CDFC3921A7844E2BFF"
    );
    private static readonly byte[] RandomBytesHash = SHA256.HashData(RandomBytes);
    private static readonly IPEndPoint EndPoint = new(IPAddress.Loopback, 0);
    private readonly LiteServerAddress _address;
    private readonly TcpListener _listener;
    private readonly AdnlTcpConnection _client;
    private bool _isDisposed = false;
    public AdnlTcpConnectionTest()
    {
        _listener = new(EndPoint);
        _listener.Start();
        _address = new LiteServerAddress(
            ServerKeyPair.PublicKey,
            EndPoint.Address,
            ((IPEndPoint)_listener.LocalEndpoint).Port
        );
        _client = new((IPubCipherKey)_address.Id, _address.IpEndPoint, new(), ClientKeyPair, RandomBytes);
    }

    [Fact]
    public async Task SuccessConnect()
    {
        _ = _client.ConnectAsync(CancellationToken.None);
        TcpClient tcpClient = await _listener.AcceptTcpClientAsync(TestContext.Current.CancellationToken);
        byte[] buffer = new byte[AdnlTcpCore.HandshakePacketSize];

        await tcpClient.GetStream().ReadExactlyAsync(buffer, TestContext.Current.CancellationToken);

        AssertPacket(buffer);
    }
    private static void AssertPacket(byte[] buffer)
    {
        TLReader reader = new(buffer);
        Hash publicKeyHash = new(ref reader);
        ReadOnlySpan<byte> peerPublicKey = reader.ReadBytes(Hash.BytesSize);
        ReadOnlySpan<byte> randomBytesHash = reader.ReadBytes(Hash.BytesSize);
        ReadOnlySpan<byte> randomBytes = reader.ReadBytes(AdnlTcpCore.RandomBytesSize);

        using AesCounter aesCtr = ServerKeyPair.CreateAesCounter(peerPublicKey, randomBytesHash);
        aesCtr.Transform(buffer.AsSpan(AdnlTcpCore.RandomBytesPosition));

        Assert.Equal(ServerKeyPair.PublicKey.GetHash(), publicKeyHash);
        Assert.True(ClientKeyPair.PublicKey.AsSpan().SequenceEqual(peerPublicKey));
        Assert.True(RandomBytesHash.AsSpan().SequenceEqual(randomBytesHash));
        Assert.True(RandomBytes.AsSpan().SequenceEqual(randomBytes));
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed)
            return;

        _isDisposed = true;
        _listener.Dispose();
        _client.Dispose();
    }
}