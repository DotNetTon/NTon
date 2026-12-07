using System.Net;
using System.Threading.Channels;
using NTon.Adnl.Connections;
using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Queries;
using NTon.Adnl.RLDP.TL;
using NTon.Adnl.TL;
using NTon.FEC;
using NTon.FEC.RaptorQ.Math;
using NTon.TL;
using NTon.Utils;

namespace NTon.Adnl.RLDP;

/// <summary>
/// Represents an RLDP client to communicate with a remote peer by RLDP protocol.
/// </summary>
/// <inheritdoc cref="AdnlUdpClient{TClient}"/>
public abstract class RldpClient<TClient> : AdnlUdpClient<TClient>, IRldpClient, IAsyncDisposable
    where TClient : AdnlUdpClient<TClient>
{
    public int MaxAnswerSize => 263168;
    public TimeSpan ReceiveTimeout { get; } = TimeSpan.FromSeconds(30);
    public QueryManager RldpQueryManager { get; }

    private readonly RldpSenderCollection _senders;
    private readonly RldpReceiverCollection _receivers;
    private readonly CancellationTokenSource _cts = new();
    private readonly Channel<RldpSender> _answerChannel;
    private readonly Task[] _answerChannelWorkers;
    private bool _isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="RldpClient{TClient}"/> class.
    /// </summary>
    /// <inheritdoc/>
    protected RldpClient(
        AdnlUdpServer<TClient> udpServer,
        IAdnlNode peerNode,
        IPEndPoint remoteEndPoint,
        AdnlClientType clientType
    ) : base(udpServer, peerNode, remoteEndPoint, clientType)
    {
        RldpQueryManager = new(Logger);
        _senders = new();
        _receivers = new(ReceiveTimeout, udpServer.LoggerFactory);
        _answerChannel = Channel.CreateBounded<RldpSender>(new BoundedChannelOptions(100)
        {
            SingleReader = false,
            SingleWriter = false
        }, OnRldpSenderDropped);

        _answerChannelWorkers = new Task[Environment.ProcessorCount * 2];

        for (int i = 0; i < _answerChannelWorkers.Length; i++)
            _answerChannelWorkers[i] = AnswerChannelWorker();
    }
    protected override ITLSchema? HandleCustom(ITLSchema request)
    {
        return request switch
        {
            IRldpConfirm confirm => OnConfirm(confirm),
            IRldpComplete complete => OnComplete(complete),
            IRldpMessagePart part => OnMessagePart(part),
            _ => null
        };
    }
    public virtual async Task<T> ExecuteRldpQuery<T>(
        RldpQueryParams queryParams,
        CancellationToken cancellationToken = default
    ) where T : IDeserializableTLSchema
    {

        QueryTask<T> queryTask = RldpQueryManager.Create<T>(
            queryParams.RldpQuery.QueryId,
            queryParams.RldpQuery.Data.Value
        );

        await using (cancellationToken.UnsafeRegister(CancellationCallback, queryTask))
        {
            try
            {
                await SendRldpMessage(queryParams.CreateSender(), cancellationToken).ConfigureAwait(false);

#if DEBUG
                Logger?.Trace($"Query '{queryTask.Id.ToString(BytesEncoding.Base64)}' was sent.");
#endif
            }
            catch (Exception e)
            {
                queryTask.TryFail(e);
            }

            return await queryTask.Task.ConfigureAwait(false);
        }
    }
    private async Task SendRldpMessage(RldpSender sender, CancellationToken cancellationToken = default)
    {
        if (!_senders.TryAdd(sender.TransferId, sender, DateTime.UtcNow))
            throw new Exception($"Outgoing transfer with ID '{sender.TransferId}' exist already.");

        byte[] dataBuffer = sender.FecProtocol.RentBuffer();
        Memory<byte> dataMemory = new(dataBuffer, 0, sender.FecProtocol.SymbolSize);

        try
        {
            while (!_isDisposed && !sender.IsCompleted && !cancellationToken.IsCancellationRequested)
            {
                ITLSchema part = sender.GetNextMessage(dataMemory);

                await SendCustom(part, cancellationToken).ConfigureAwait(false);
                await Task.Delay(20, cancellationToken).ConfigureAwait(false);
            }
        }
        finally
        {
            sender.FecProtocol.ReturnBuffer(dataBuffer);
        }
    }
    protected abstract ITLSchema? OnRldpQuery(ITLSchema request);
    private ITLSchema? OnConfirm(IRldpConfirm confirm)
    {
        if (_senders.TryGetValue(confirm.TransferId, out IRldpSender? sender))
            sender.OnConfirm(confirm);

        return null;
    }
    private ITLSchema? OnComplete(IRldpComplete complete)
    {
        if (_senders.TryRemove(complete.TransferId, out IRldpSender? sender))
            sender.OnComplete(complete);

        return null;
    }
    private ITLSchema OnMessagePart(IRldpMessagePart part)
    {
        _receivers.GetOrAdd(part.TransferId, part, out IRldpReceiver receiver);

        if (receiver.AddPart(part, out ITLSchema response))
            Task.Factory.StartNew(() => OnCompleteReceive(receiver));

        return response;
    }
    private void OnCompleteReceive(IRldpReceiver receiver)
    {
        try
        {
            byte[] data = receiver.Decode();
            TLReader reader = new(data);
            uint opCode = reader.ReadUInt32();

            if (opCode == RldpAnswer.OpCode)
            {
                RldpAnswerSlim answer = new(ref reader);
                RldpQueryManager.OnAnswerReceived(answer.QueryId, answer.Data);
            }
            else if (opCode == RldpQuery.OpCode)
            {
                RldpQuerySlim query = new(ref reader);
                ITLSchema? response = OnRldpQuery(query.Data.Value);

                if (response is null)
                    return;

                RldpAnswer answer = new()
                {
                    QueryId = query.QueryId,
                    Data = new(response)
                };
                RldpSender sender = RldpSender.Create(
                    receiver.RldpVersion,
                    Hash.CreateRandom(),
                    TonRaptorQ.Instance,
                    answer.ToBytes(true)
                );

                _answerChannel.Writer.TryWrite(sender);
            }
            else
            {
                Logger?.Warn($"Received unexpected schema with opcode '{opCode}'.");
            }
        }
        catch (GaussianEliminationException) { }
        catch (Exception e)
        {
            Logger?.Error(nameof(OnCompleteReceive), e);
        }
    }
    private async Task AnswerChannelWorker()
    {
        ChannelReader<RldpSender> reader = _answerChannel.Reader;

        while (!_isDisposed)
        {
            if (!await reader.WaitToReadAsync(CancellationToken.None).ConfigureAwait(false))
                continue;

            while (reader.TryRead(out RldpSender? sender))
            {
                try
                {
                    await SendRldpMessage(sender, _cts.Token).ConfigureAwait(false);
                }
                catch (OperationCanceledException) { }
                catch (Exception e)
                {
                    Logger?.Error(nameof(AnswerChannelWorker), e);
                }
            }
        }
    }
    private void OnRldpSenderDropped(RldpSender sender)
    {
        Logger?.Warn(
            $"The answer sender '{sender.TransferId.ToString(BytesEncoding.Base64)}' " +
            $"was dropped by a queue overflow."
        );
    }
    private static void CancellationCallback(object? state, CancellationToken cancellationToken)
    {
        if (state is not IQueryTask queryTask)
            return;

        queryTask.TryCancel(cancellationToken);
    }
    public async ValueTask DisposeAsync()
    {
        Dispose(true);
        await Task.WhenAll(_answerChannelWorkers).ConfigureAwait(false);
        GC.SuppressFinalize(this);
    }
    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (!_isDisposed)
        {
            _isDisposed = true;

            _answerChannel.Writer.Complete();
            _cts.Cancel();
            _cts.Dispose();
            _receivers.Dispose();
        }
    }
}