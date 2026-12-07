using System.Net;
using NTon.Adnl.Connections.Quic.Interop;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Connections.Quic;

public abstract class AdnlQuicClient : IAdnlQuicClient
{
    private const QuicSendFlags SendFlags = QuicSendFlags.Start | QuicSendFlags.Fin;
    public bool IsConnected => _connection.IsConnected;
    public AdnlClientType Type { get; }
    public IPubCipherKey PublicKey { get; }
    public IPEndPoint RemoteEndPoint => _connection.RemoteEndPoint;
    public int CreateDate { get; } = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

    /// <summary>
    /// The logger of this ADNL client.
    /// </summary>
    protected ILogger? Logger { get; }

    private readonly IMsQuicConnection _connection;
    private bool _isDisposed;
    protected AdnlQuicClient(IMsQuicConnection connection, ILoggerFactory? loggerFactory = null)
    {
        _connection = connection;
        Type = connection.Incoming ? AdnlClientType.Incoming : AdnlClientType.Outgoing;
        PublicKey = connection.PublicKey.ToTonPublicKey();
        Logger = loggerFactory?.CreateLogger(
            $"{GetType().Name}|{PublicKey.GetHash().ToString(BytesEncoding.Base64)}"
        );
    }
    protected abstract ITLSchema HandleQuery(ITLSchema request);
    protected abstract void HandleMessage(ITLSchema request);
    public async Task<T> ExecuteQuery<T>(ITLSchema request, CancellationToken cancellationToken = default)
        where T : IDeserializableTLSchema
    {
        using IMsQuicStream stream = _connection.OpenStream();
        QuicQuerySlim quicQuery = new(request);
        byte[] buffer = new byte[quicQuery.PayloadSize];

        quicQuery.SerializeTo(buffer);

        try
        {
            await stream.Send(buffer, SendFlags, cancellationToken).ConfigureAwait(false);

            ReadOnlyMemory<byte> data = await stream.Receive(cancellationToken).ConfigureAwait(false);
            QuicAnswerSlim quicAnswer = new(data.Span);

            return TLSchemaMap.DeserializeSchema<T>(quicAnswer.Data);
        }
        catch (OperationCanceledException)
        {
            await stream.Abort().ConfigureAwait(false);

            throw;
        }
    }
    public async Task AcceptRequest(CancellationToken cancellationToken = default)
    {
        using IMsQuicStream stream = await _connection.AcceptStream(cancellationToken).ConfigureAwait(false);

        try
        {
            ReadOnlyMemory<byte> data = await stream.Receive(cancellationToken).ConfigureAwait(false);
            QuicRequestSlim quicRequest = new(data.Span);
            ITLSchema request = TLSchemaMap.Deserialize(quicRequest.Data);

            if (quicRequest.IsQuery)
            {
#if DEBUG
                Logger?.Debug($"Received query from stream with flags {stream.Flags}.");
#endif
                ITLSchema response = HandleQuery(request);
                QuicAnswer answer = new() { Data = new(response) };
                byte[] buffer = answer.ToBytes(true);

                await stream.Send(buffer, QuicSendFlags.Fin, cancellationToken).ConfigureAwait(false);
            }
            else
            {
#if DEBUG
                Logger?.Debug($"Received message from stream with flags {stream.Flags}.");
#endif
                HandleMessage(request);
            }
        }
        catch (Exception e)
        {
            Logger?.Error(nameof(AcceptRequest), e);

            if (e is TLReaderException ex)
                ex.ReaderData.ShowBytes();

            await stream.Abort().ConfigureAwait(false);
        }
    }
    public Task SendMessage(ITLSchema request, CancellationToken cancellationToken = default)
    {
        return Task.CompletedTask;
    }
    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore().ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }
    protected virtual async ValueTask DisposeAsyncCore()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        await _connection.Shutdown().ConfigureAwait(false);
        _connection.Dispose();
    }
}