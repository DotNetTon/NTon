using System.Net;
using NTon.Adnl.Queries;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Connections.Udp;

/// <summary>
/// Represents an ADNL UDP client to communicate with a remote peer.
/// </summary>
/// <typeparam name="TClient">The type that override this abstract class.</typeparam>
public abstract class AdnlUdpClient<TClient> : AdnlClient, IAdnlUdpClient
    where TClient : AdnlUdpClient<TClient>
{
    /// <summary>
    /// The channel of the client.
    /// </summary>
    internal ClientChannel? Channel => _channelManager.Channel;

    /// <summary>
    /// The root channel to encrypt packets that will be sent to the remote peer.
    /// </summary>
    internal RootChannel RootChannel { get; }

    /// <summary>
    /// The ADNL UDP server that operates with this type of client.
    /// </summary>
    protected internal AdnlUdpServer<TClient> UdpServer { get; }
    public IAdnlNode Node { get; }
    public bool IsChannelEstablished => Channel is not null;

    /// <summary>
    /// The packet sequence of this connection.
    /// </summary>
    private readonly PacketSequence _packetSequence;
    private readonly MessageParts _parts = new();
    private readonly ClientChannelManager _channelManager;
    private bool _isDisposed;

#if DEBUG
    private readonly IPacketDumper? _packetDumper;
#endif

    /// <summary>
    /// Initializes a new instance of the <see cref="AdnlUdpClient{TClient}"/> class.
    /// </summary>
    /// <param name="udpServer"><inheritdoc cref="UdpServer" path="/summary"/></param>
    /// <param name="peerNode"><inheritdoc cref="Node" path="/summary"/></param>
    /// <param name="clientType"><inheritdoc cref="Type" path="/summary"/></param>
    /// <inheritdoc cref="AdnlClient(IPubCipherKey, IPEndPoint, Logging.ILoggerFactory?)"/>
    public AdnlUdpClient(
        AdnlUdpServer<TClient> udpServer,
        IAdnlNode peerNode,
        IPEndPoint remoteEndPoint,
        AdnlClientType clientType
    ) : base(clientType, (IPubCipherKey)peerNode.Id, remoteEndPoint, udpServer.LoggerFactory)
    {
        Node = peerNode;
        RootChannel = new(new(), PublicKey);
        UdpServer = udpServer;

        _packetSequence = new(CreateDate, Logger);
        _packetSequence.Reinit(peerNode.AddressList.ReinitDate, out _);
        _channelManager = new(
            UdpServer.Keys.PublicKey,
            PublicKey,
            new ClientChannelStorage<TClient>(this),
            Logger
        );

#if DEBUG
        _packetDumper = udpServer.Config.PacketDumpFactory?.CreateDumper(this);
#endif
    }
    internal override async Task SendMessage(ITLSchema message, CancellationToken cancellationToken = default)
    {
        if (message is not IAdnlMessage adnlMessage)
            throw new InvalidOperationException($"Only schemas assigned by '{nameof(IAdnlMessage)}' can be sent.");

        await SendPacket(
            [adnlMessage],
            IsChannelEstablished ? Channel! : RootChannel,
            cancellationToken
        ).ConfigureAwait(false);
    }
    private PacketContentsSlim CreatePacketToSend(AdnlUdpChannel channel, List<IAdnlMessage> messages)
    {
        if (channel is RootChannel)
        {
            bool fromShort = false;

            _channelManager.AppendCreateChannelMessage(messages);

            return new()
            {
                From = !fromShort ? UdpServer.AdnlNode.Id : null,
                FromShort = fromShort ? UdpServer.AdnlNode.IdShort : null,
                Message = messages.Count == 1 ? messages[0] : null,
                Messages = messages.Count > 1 ? messages : null,
                Addresses = UdpServer.AdnlNode.AddressList with
                {
                    ReinitDate = CreateDate,
                    Version = CreateDate
                },
                SeqNo = _packetSequence.GetNextSeqNo(),
                ConfirmSeqNo = _packetSequence.ConfirmSeqNo,
                RecvAddrListVersion = Node.AddressList.Version,
                ReinitDate = CreateDate,
                DstReinitDate = _packetSequence.ReinitDate,
                SignKeyPair = UdpServer.Keys // use it for PacketContentsSlim
            };

            // use it for PacketContents
            //.GenerateRand().Sign(UdpServer.Keys);
        }
        else
        {
            return new()
            {
                Message = messages.Count == 1 ? messages[0] : null,
                Messages = messages.Count > 1 ? messages : null,
                SeqNo = _packetSequence.GetNextSeqNo(),
                ConfirmSeqNo = _packetSequence.ConfirmSeqNo
            };

            // use it for PacketContents
            //.GenerateRand();
        }
    }
    private int SerializePacketToSend(AdnlUdpChannel channel, List<IAdnlMessage> messages, byte[] buffer)
    {
        PacketContentsSlim packet = CreatePacketToSend(channel, messages);
        int bufferSize = channel.GetBufferSize(packet);
        channel.SerializePacket(buffer.AsSpan(0, bufferSize), packet);

#if DEBUG
        bool isClientChannel = channel is ClientChannel;

        Logger?.Trace(
            $"Send {(isClientChannel ? "channel" : "root")} packet " +
            $"(seqno: '{packet.SeqNo}', confirm seqno: {packet.ConfirmSeqNo})."
        );

        _packetDumper?.Post(packet, isClientChannel, true);
#endif

        return bufferSize;
    }
    private async ValueTask SendPacket(
        List<IAdnlMessage> messages,
        AdnlUdpChannel channel,
        CancellationToken cancellationToken
    )
    {
        byte[] buffer = UdpServer.NetworkManager.SendBuffers.Rent();

        try
        {
            int bufferSize = SerializePacketToSend(channel, messages, buffer);
            ReadOnlyMemory<byte> data = new(buffer, 0, bufferSize);

            await UdpServer.NetworkManager.SendPacket(
                data,
                RemoteEndPoint,
                cancellationToken
            ).ConfigureAwait(false);

            UpdateLastSendTime();
        }
        finally
        {
            UdpServer.NetworkManager.SendBuffers.Return(buffer);
        }
    }
    internal ValueTask PostPacket(
        PacketContentsSlim packet,
        AdnlUdpChannel channel,
        IPEndPoint remoteEndPoint,
        CancellationToken cancellationToken = default
    )
    {
#if DEBUG
        bool isClientChannel = channel is ClientChannel;

        Logger?.Trace(
            $"Received {(isClientChannel ? "channel" : "root")} packet " +
            $"(seqno: '{packet.SeqNo}', confirm seqno: {packet.ConfirmSeqNo})."
        );

        _packetDumper?.Post(packet, isClientChannel, false);
#endif

        List<IAdnlMessage> messages = HandlePacket(packet, remoteEndPoint);

        return messages.Count > 0
            ? SendPacket(messages, channel, cancellationToken)
            : ValueTask.CompletedTask;
    }

    /// <summary>
    /// Handles a query data contained in <see cref="AdnlQuery.Data"/>.
    /// A response to the query will be wrapped by <see cref="AdnlAnswer"/> and sent to the peer.
    /// </summary>
    /// <param name="request">The query data.</param>
    /// <returns>The query response.</returns>
    protected abstract ITLSchema? HandleQuery(ITLSchema request);

    /// <summary>
    /// Handles a custom data contained in <see cref="AdnlCustom.Data"/>.
    /// A response (if exist) to the custom data will be wrapped by <see cref="AdnlCustom"/> and sent to the peer.
    /// </summary>
    /// <param name="request">The custom data.</param>
    /// <returns>The response to custom data.</returns>
    protected abstract ITLSchema? HandleCustom(ITLSchema request);
    private List<IAdnlMessage> HandlePacket(PacketContentsSlim packet, IPEndPoint remoteEndPoint)
    {
        PacketSequence.CheckResult checkResult = _packetSequence.CheckIncomingPacket(packet);

        if (checkResult == PacketSequence.CheckResult.Drop)
        {
            return [];
        }

#if DEBUG
        if (checkResult != PacketSequence.CheckResult.Accept)
        {
            Logger?.Debug(
                $"Check packet result '{checkResult}'. " +
                $"seqno: {_packetSequence.SeqNo}, confirm seqno: {_packetSequence.ConfirmSeqNo}."
            );
        }
#endif

        if (!RemoteEndPoint.Equals(remoteEndPoint))
        {
            Logger?.Info(
                $"The endpoint ({remoteEndPoint}) of a packet doesn't equal the origin endpoint '{RemoteEndPoint}'."
            );

            RemoteEndPoint = remoteEndPoint;
        }

        UpdateLastReceiveTime();

        int countMessages = 1 + (packet.Messages?.Count ?? 0);
        List<IAdnlMessage> messages = new(countMessages);

        if (packet.Message is not null)
            messages.Add(packet.Message);

        if (packet.Messages is not null)
            messages.AddRange(packet.Messages);

        for (int i = 0; i < messages.Count; i++)
        {
            IAdnlMessage? response = HandleMessage(messages[i]);

            if (response is not null)
                messages[i] = response;
            else
                messages.RemoveAt(i--);
        }

        if (checkResult == PacketSequence.CheckResult.Reinit)
        {
            foreach (IQueryTask queryTask in QueryManager.GetQueries())
                messages.Add((IAdnlMessage)queryTask.Data);
        }

        return messages;
    }
    internal IAdnlMessage? HandleMessage(IAdnlMessage message)
    {
        try
        {
            switch (message)
            {
                case AdnlCreateChannel createChannel:
                    return _channelManager.OnCreateChannel(createChannel);
                case AdnlConfirmChannel confirmChannel:
                    _channelManager.OnConfirmChannel(confirmChannel);
                    break;
                case AdnlQuery query:
                    return OnQuery(query);
                case AdnlAnswer answer:
                    QueryManager.OnAnswerReceived(answer);
                    break;
                case AdnlCustom custom:
                    return OnCustom(custom);
                case AdnlPart part:
                    return OnPart(part);
                case AdnlNop: break;
                default:
                    Logger?.Info($"Unknow ADNL message: {message}");
                    break;
            }
        }
        catch (Exception e)
        {
            Logger?.Error(nameof(HandleMessage), e);
        }

        return null;
    }
    internal AdnlAnswer? OnQuery(AdnlQuery query)
    {
        ITLSchema? response = HandleQuery(query.Data.Value);

        if (response is not null)
        {
            return new AdnlAnswer
            {
                QueryId = query.QueryId,
                Data = new(response)
            };
        }

        return null;
    }
    private AdnlCustom? OnCustom(AdnlCustom custom)
    {
        ITLSchema? response = HandleCustom(custom.Data.Value);

        return response is not null
            ? new AdnlCustom { Data = new(response) }
            : null;
    }
    private IAdnlMessage? OnPart(AdnlPart part)
    {
        if (_parts.Post(part, out ReadOnlyMemory<byte>? data))
        {
            ITLSchema partedMessage = TLSchemaMap.Deserialize(data.Value.Span);

            if (partedMessage is not AdnlPart && partedMessage is IAdnlMessage message)
                return HandleMessage(message);
        }

        return null;
    }
    protected override void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            if (disposing)
            {
                UdpServer.Clients.TryRemoveClient(this);
                _channelManager.Dispose();
                RootChannel.Dispose();

#if DEBUG
                _packetDumper?.Dispose();
#endif
            }
        }
    }
}