using System.Buffers;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using NTon.Adnl.Crypto;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Connections.Tcp;

/// <summary>
/// Represents an ADNL connection via TCP socket.
/// </summary>
internal class AdnlTcpConnection : AdnlTcpCore
{
    /// <inheritdoc cref="AdnlTcpClient.Config"/>
    public AdnlTcpClientConfig Config { get; }

    private readonly TcpClient _tcpClient;
    private readonly AdnlEd25519KeyPair _keys;
    private readonly IPubCipherKey _peerPublicKey;
    private readonly IPEndPoint _remoteEndPoint;
    private readonly ReadOnlyMemory<byte> _randomBytes;
    private readonly AesCounter _encryptor;
    private readonly AesCounter _decryptor;
    private readonly Memory<byte> _headerBuffer;
    private bool _isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdnlTcpConnection"/> class.
    /// </summary>
    /// <param name="config">The ADNL TCP client configuration.</param>
    public AdnlTcpConnection(IPubCipherKey publickKey, IPEndPoint remoteEndPoint, AdnlTcpClientConfig config)
        : this(publickKey, remoteEndPoint, config, new(), RandomNumberGenerator.GetBytes(RandomBytesSize)) { }
    public AdnlTcpConnection(
        IPubCipherKey publickKey,
        IPEndPoint remoteEndPoint,
        AdnlTcpClientConfig config,
        AdnlEd25519KeyPair keys,
        ReadOnlyMemory<byte> randomBytes
    )
    {
        Config = config;
        _tcpClient = new()
        {
            SendBufferSize = Config.SendBufferSize,
            ReceiveBufferSize = Config.ReceiveBufferSize,
            SendTimeout = (int)Config.SendTimeout.TotalMicroseconds,
            ReceiveTimeout = (int)Config.ReceiveTimeout.TotalMicroseconds,
        };
        _keys = keys;
        _peerPublicKey = publickKey;
        _remoteEndPoint = remoteEndPoint;
        _randomBytes = randomBytes;
        _encryptor = new(_randomBytes.Slice(32, 32), _randomBytes.Slice(80, 16));
        _decryptor = new(_randomBytes[..32], _randomBytes.Slice(64, 16));
        _headerBuffer = new byte[AdnlTcpPacket.PacketSize];
    }

    /// <summary>
    /// Connects to the remote party.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="IOException"/>
    /// <exception cref="TaskCanceledException"/>
    /// <exception cref="AdnlException"/>
    public async Task ConnectAsync(CancellationToken cancellationToken)
    {
        using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(Config.ConnectTimeout);

        await _tcpClient.Client.ConnectAsync(_remoteEndPoint, cts.Token).ConfigureAwait(false);

        if (!_tcpClient.Connected)
            throw new AdnlException("The connection is not established.");

        await HandshakeAsync(cts.Token).ConfigureAwait(false);
    }

    /// <summary>
    /// Reads an ADNL packet.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the readed ADNL packet.</returns>
    /// <exception cref="IOException"/>
    /// <exception cref="TaskCanceledException"/>
    /// <exception cref="EndOfStreamException"/>
    /// <exception cref="AdnlException"/>
    public async Task<AdnlTcpPacket> ReadPacketAsync(CancellationToken cancellationToken)
    {
        NetworkStream stream = _tcpClient.GetStream();
        int read = await stream.ReadAsync(_headerBuffer, cancellationToken).ConfigureAwait(false);

        if (read == 0)
            throw new EndOfStreamException();

        using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(Config.ReceiveTimeout);

        if (read < _headerBuffer.Length)
            await stream.ReadExactlyAsync(_headerBuffer[read..], cts.Token).ConfigureAwait(false);

        _decryptor.Transform(_headerBuffer.Span);

        int packetSize = AdnlTcpPacket.DetectSize(_headerBuffer.Span);
        ArraySegment<byte> body = new byte[packetSize];

        await stream.ReadExactlyAsync(body, cts.Token).ConfigureAwait(false);
        _decryptor.Transform(body);

        AdnlTcpPacket packet = new(body);

        return !packet.ValidateCheckSum()
            ? throw new AdnlException("ADNL packet is broken. Invalid checksum.")
            : packet;
    }

    /// <summary>
    /// Sends data to the remote party.
    /// </summary>
    /// <param name="data">The data.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="IOException"/>
    /// <exception cref="TaskCanceledException"/>
    public async Task SendDataAsync(ArraySegment<byte> data, CancellationToken cancellationToken)
    {
        _encryptor.Transform(data);

        using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(Config.SendTimeout);

        await _tcpClient.GetStream().WriteAsync(data, cts.Token).ConfigureAwait(false);
    }

    /// <summary>
    /// Does handshake with the remote party.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="IOException"/>
    /// <exception cref="TaskCanceledException"/>
    /// <exception cref="EndOfStreamException"/>
    /// <exception cref="AdnlException"/>
    private async Task HandshakeAsync(CancellationToken cancellationToken)
    {
        byte[] buffer = ArrayPool<byte>.Shared.Rent(HandshakePacketSize);
        ArraySegment<byte> packetData = new(buffer, 0, HandshakePacketSize);
        SerializeHandshakePacket(packetData);

        try
        {
            await _tcpClient.GetStream().WriteAsync(packetData, cancellationToken).ConfigureAwait(false);
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(buffer);
        }

        AdnlTcpPacket packet = await ReadPacketAsync(cancellationToken).ConfigureAwait(false);

        if (packet.PayloadSize > 0)
            throw new AdnlException($"Handshake answer has size {packet.PayloadSize} bytes. Must be the empty packet.");
    }
    private void SerializeHandshakePacket(ArraySegment<byte> buffer)
    {
        TLWriter writer = new(buffer);
        Span<byte> hash = stackalloc byte[Hash.BytesSize];

        SHA256.HashData(_randomBytes.Span, hash);
        writer.WriteSchema(_peerPublicKey.GetHash(), false);
        writer.Write(_keys.PublicKey.AsSpan());
        writer.Write(hash);
        writer.Write(_randomBytes.Span);

        using AesCounter aesCtr = _keys.CreateAesCounter(_peerPublicKey.AsSpan(), hash);
        aesCtr.Transform(buffer.AsSpan(RandomBytesPosition));
    }
    protected override void Dispose(bool disposing)
    {
        if (_isDisposed)
            return;

        _isDisposed = true;
        _tcpClient.Dispose();
        _encryptor.Dispose();
        _decryptor.Dispose();
    }
    ~AdnlTcpConnection() => Dispose(false);
}