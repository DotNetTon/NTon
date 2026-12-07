using System.Net;
using System.Threading.Channels;
using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Crypto.Ed25519;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Connections.Udp;

/// <summary>
/// Represents an ADNL UDP server that
/// allows communication with a remote peer in a specific protocol, such as DHT or overlay.
/// </summary>
/// <inheritdoc cref="IAdnlUdpServer{TClient}"/>
public abstract class AdnlUdpServer<TClient> : IAdnlUdpServer<TClient>
    where TClient : AdnlUdpClient<TClient>
{
    public int StartTime { get; } = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    public IPEndPoint LocalEndPoint { get; }
    public IPEndPoint PublicEndPoint { get; private set; }
    public AdnlEd25519KeyPair Keys { get; }
    public AdnlNode AdnlNode { get; private set; }
    public AdnlUdpClientsList<TClient> Clients { get; }
    public ILoggerFactory? LoggerFactory { get; }
    protected ILogger? Logger { get; }
    internal AdnlUdpNetworkManager NetworkManager { get; }
    internal AdnlUdpServerConfig Config { get; }

    private readonly CancellationTokenSource _cts = new();
    private readonly Channel<AdnlUdpPacket> _packetChannel;
    private readonly Task[] _packetChannelWorkers;
    private readonly Hash _publicKeyHash;
    private readonly RootChannel _rootChannel;
    private int _started;
    private bool _isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="AdnlUdpServer{TClient}"/> class with specified server config.
    /// </summary>
    /// <param name="config">The ADNL UDP server config.</param>
    /// <param name="loggerFactory"><inheritdoc cref="LoggerFactory" path="/summary"/></param>
    public AdnlUdpServer(AdnlUdpServerConfig config, ILoggerFactory? loggerFactory = null)
    {
        _publicKeyHash = config.ServerKeys.PublicKey.GetHash();
        _rootChannel = new(config.ServerKeys, config.ServerKeys.PublicKey);
        _packetChannel = Channel.CreateUnbounded<AdnlUdpPacket>(new()
        {
            AllowSynchronousContinuations = false,
            SingleWriter = true,
            SingleReader = false
        });
        _packetChannelWorkers = new Task[config.MaxDegreeOfParallelism];

        for (int i = 0; i < _packetChannelWorkers.Length; i++)
            _packetChannelWorkers[i] = PacketChannelWorker();

        Config = config;
        LoggerFactory = loggerFactory;
        Logger = loggerFactory?.CreateLogger(GetType().Name);
        Keys = config.ServerKeys;
        Clients = new(ClientFactory, Logger);
        NetworkManager = new AdnlUdpNetworkManager(config, _packetChannel.Writer, loggerFactory);
        LocalEndPoint = PublicEndPoint = NetworkManager.LocalEndPoint;
        AdnlNode = CreateNodeInfo(config.ServerKeys.PublicKey);
    }
    public virtual async Task<bool> Start()
    {
        if (Interlocked.CompareExchange(ref _started, 1, 0) == 0)
        {
            if (Config.EndPoint.PublicEndPoint is not null)
            {
                PublicEndPoint = Config.EndPoint.PublicEndPoint;
            }
            else
            {
                IPublicIPResolver resolver = Config.EndPoint.PublicIPResolver ?? StunResolver.Instance;
                PublicEndPoint = await resolver.ResolveAsync(NetworkManager.Socket).ConfigureAwait(false);
            }

            AdnlNode = CreateNodeInfo(Keys.PublicKey, PublicEndPoint);
            NetworkManager.Start();

            Logger?.Info(
                $"Server started at local '{LocalEndPoint}', public '{PublicEndPoint}' endpoints " +
                $"with public key hash '{AdnlNode.IdShort.Id.ToString(BytesEncoding.Base64)}'."
            );

            return true;
        }

        return false;
    }
    public TClient GetOrAddClient(IAdnlNode peerNode, int addressIndex = 0)
    {
        if (peerNode.Id is not IPubCipherKey)
        {
            throw new ArgumentException(
                $"The public key of the node must be assigned by the '{nameof(IPubCipherKey)}' interface. " +
                $"'{peerNode.Id.GetType().Name}' was passed.",
                nameof(peerNode)
            );
        }

        IReadOnlyList<IAdnlAddress> addresses = peerNode.AddressList.Addresses;

        if (addresses.Count == 0)
        {
            throw new ArgumentException(
                $"The node must contain at least one address.",
                nameof(peerNode)
            );
        }

        if (addressIndex < 0 || addressIndex >= addresses.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(addressIndex),
                $"The specified address index is outside the address list of the node. " +
                $"The list size is {addresses.Count}, " +
                $"and the specified index is {addressIndex}."
            );
        }

        if (addresses[addressIndex] is not IAdnlEndPoint adnlEndPoint)
        {
            throw new ArgumentException(
                $"The node's address with index '{addressIndex}' " +
                $"must be assigned by the '{nameof(IAdnlEndPoint)}' interface. " +
                $"'{addresses[addressIndex].GetType().Name}' was passed.",
                nameof(peerNode)
            );
        }

        return Clients.GetOrAdd(peerNode, adnlEndPoint.IpEndPoint);
    }

    /// <summary>
    /// Creates an ADNL UDP client instance with specified parameters.
    /// </summary>
    /// <returns>The client instance.</returns>
    /// <inheritdoc cref="AdnlUdpClient{TClient}"/>
    protected internal abstract TClient ClientFactory(
        IAdnlNode peerNode,
        IPEndPoint remoteEndPoint,
        AdnlClientType clientType
    );
    private AdnlNode CreateNodeInfo(IPublicKey serverPublicKey, IPEndPoint? publicEndPoint = null)
    {
        IReadOnlyList<IAdnlAddress> addresses = [];

        if (publicEndPoint is not null)
        {
            if (publicEndPoint.Address.Equals(IPAddress.Any))
            {
                throw new ArgumentException(
                    $"The IP address of the '{publicEndPoint}' must not by Any.",
                    nameof(publicEndPoint)
                );
            }

            if (publicEndPoint.Port == 0)
            {
                throw new ArgumentException(
                    $"The port of the '{publicEndPoint}' must not be zero.",
                    nameof(publicEndPoint)
                );
            }

            addresses = [new UdpAddress(publicEndPoint)];
        }

        return new()
        {
            Id = serverPublicKey,
            AddressList = new()
            {
                Addresses = addresses,
                Version = StartTime,
                ReinitDate = StartTime
            }
        };
    }
    private async Task PacketChannelWorker()
    {
        ChannelReader<AdnlUdpPacket> reader = _packetChannel.Reader;

        while (!_isDisposed)
        {
            if (!await reader.WaitToReadAsync().ConfigureAwait(false))
                continue;

            while (reader.TryRead(out AdnlUdpPacket udpPacket))
            {
                try
                {
                    await ProcessUdpPacket(udpPacket).ConfigureAwait(false);
                }
#if DEBUG
                catch (Ed25519Exception e)
                {
                    Logger?.Trace(e.Message);
                }
                catch (TLReaderException e)
                {
                    Logger?.Debug(e.Message);
                    Logger?.Debug(Convert.ToBase64String(e.ReaderData.Span));
                }
#else
                        catch (Ed25519Exception) { }
                        catch (TLReaderException) { }
#endif
                catch (Exception e)
                {
                    Logger?.Error("Process data error.", e);
                }
                finally
                {
                    udpPacket.ReturnBuffer();
                }
            }
        }
    }
    private ValueTask ProcessUdpPacket(AdnlUdpPacket udpPacket)
    {
        if (_publicKeyHash.Equals(udpPacket.RecipientId))
        {
            PacketContentsSlim packet = _rootChannel.DeserializePacketSlim(udpPacket.Data.Span);

            return ProcessRootPacket(packet, udpPacket.RemoteEndPoint);
        }

        if (Clients.TryGetByChannel(udpPacket.RecipientId, out AdnlUdpClient<TClient>? udpClient))
        {
            ClientChannel? clientChannel = udpClient.Channel;

            if (clientChannel is not null)
            {
                PacketContentsSlim packet = clientChannel.DeserializePacketSlim(udpPacket.Data.Span);

                return udpClient.PostPacket(packet, clientChannel, udpPacket.RemoteEndPoint, _cts.Token);
            }

            Logger?.Error("The client is in the channel list, but it does not have a Channel object.");
        }
#if DEBUG
        else
        {
            Logger?.Trace(
                $"An incoming UDP packet with unknown recipient " +
                $"'{udpPacket.RecipientId.ToString(BytesEncoding.Base64)}' was dropped."
            );
        }
#endif

        return ValueTask.CompletedTask;
    }
    private ValueTask ProcessRootPacket(PacketContentsSlim packet, IPEndPoint remoteEndPoint)
    {
        TClient? udpClient;

        if (packet.From is IPubCipherKey publicKey)
        {
            if (!packet.VerifySign(publicKey))
                throw new Ed25519Exception($"Invalid signature of a {nameof(PacketContents)} data.");

            udpClient = Clients.GetOrAdd(publicKey, remoteEndPoint, packet.Addresses);
        }
        else if (packet.FromShort is not null)
        {
            if (!Clients.TryGetByIdShort(packet.FromShort, out udpClient))
            {
#if DEBUG
                Logger?.Trace(
                    $"An incoming root packet contains short ID '{packet.FromShort.Id.ToString(BytesEncoding.Base64)}', " +
                    $"but root client doesn't exist in clients list with this ID."
                );
#endif

                return ValueTask.CompletedTask;
            }

            if (!packet.VerifySign(udpClient.PublicKey))
                throw new Ed25519Exception($"Invalid signature of a {nameof(PacketContents)} data.");
        }
        else
        {
#if DEBUG
            Logger?.Trace("An incoming root packet doesn't contain a public key.");
#endif

            return ValueTask.CompletedTask;
        }

        return udpClient.PostPacket(packet, udpClient.RootChannel, remoteEndPoint, _cts.Token);
    }
    public async ValueTask DisposeAsync()
    {
        await DisposeAsyncCore();
        GC.SuppressFinalize(this);
    }
    protected virtual async ValueTask DisposeAsyncCore()
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        _packetChannel.Writer.TryComplete();
        await _cts.CancelAsync().ConfigureAwait(false);
        await Task.WhenAll(_packetChannelWorkers).ConfigureAwait(false);
        _cts.Dispose();
        NetworkManager.Dispose();
        Keys.Dispose();
        _rootChannel.Dispose();
    }
}