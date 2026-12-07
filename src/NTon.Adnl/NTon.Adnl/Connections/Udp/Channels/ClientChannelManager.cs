using NTon.Adnl.Crypto;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Connections.Udp;

internal class ClientChannelManager(
    IPubCipherKey ourPublicKey,
    IPubCipherKey peerPublicKey,
    IClientChannelStorage channelStorage,
    ILogger? logger = null
) : IDisposable
{
    public const int DateWindow = 60;
    public ClientChannel? Channel { get; private set; }
    public AdnlEd25519KeyPair Keys { get; } = new();
    public int OurCreateDate { get; } = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    public int PeerCreateDate { get; private set; }

    private readonly Lock _syncRoot = new();
    private bool _isDisposed;
    public AdnlConfirmChannel? OnCreateChannel(AdnlCreateChannel createChannel)
    {
        lock (_syncRoot)
        {
            if (!_isDisposed)
            {
                int date = createChannel.Date;

                if (CheckDate(ref date))
                {
                    ClientChannel channel = CreateChannel(createChannel.Key, ref date);

                    return new AdnlConfirmChannel
                    {
                        Date = OurCreateDate,
                        Key = channel.OurChannelKey,
                        PeerKey = channel.PeerChannelKey
                    };
                }
#if DEBUG
                else
                {
                    logger?.Debug($"Received too new create channel message. Date is {date}.");
                }
#endif
            }
        }

        return null;
    }
    public void OnConfirmChannel(AdnlConfirmChannel confirmChannel)
    {
        lock (_syncRoot)
        {
            if (!_isDisposed)
            {
                int date = confirmChannel.Date;

                if (CheckDate(ref date))
                {
                    if (!Keys.PublicKey.Key.Equals(confirmChannel.PeerKey))
                    {
#if DEBUG
                        logger?.Debug("Peer key of the confirm channel message is not equals to our channel public key.");
#endif

                        return;
                    }

                    CreateChannel(confirmChannel.Key, ref date);
                }
#if DEBUG
                else
                {
                    logger?.Debug($"Received too new confirm channel message. Date is {date}.");
                }
#endif
            }
        }
    }
    public void AppendCreateChannelMessage(List<IAdnlMessage> messages)
    {
        lock (_syncRoot)
        {
            if (!_isDisposed && Channel is null)
            {
                messages.Add(new AdnlCreateChannel
                {
                    Key = Keys.PublicKey.Key,
                    Date = OurCreateDate
                });
            }
        }
    }
    public void Reset()
    {
        lock (_syncRoot)
        {
            if (Channel is not null)
            {
                channelStorage.Remove(Channel.GetChannelKey());
                Channel = null;
            }
        }
    }
    private ClientChannel CreateChannel(Hash peerChannelPublicKey, ref int date)
    {
        if (Channel is not null)
        {
            if (Channel.PeerChannelKey.Equals(peerChannelPublicKey))
            {
                if (date > PeerCreateDate)
                {
#if DEBUG
                    logger?.Trace($"Peer create date '{PeerCreateDate}' updated to '{date}'.");
#endif

                    PeerCreateDate = date;
                }

                return Channel;
            }
            else if (date <= PeerCreateDate)
            {
#if DEBUG
                logger?.Debug(
                    $"Skip outdated update channel request. " +
                    $"Current peer date is '{PeerCreateDate}', received '{date}'."
                );
#endif

                return Channel;
            }

            Hash oldChannelKey = Channel.GetChannelKey();

            Channel = ChannelFactory(peerChannelPublicKey, ref date);
            channelStorage.Update(oldChannelKey, Channel.GetChannelKey());

#if DEBUG
            logger?.Debug(
                $"Channel '{oldChannelKey.ToString(BytesEncoding.Base64)}' " +
                $"updated to '{Channel.GetChannelKey().ToString(BytesEncoding.Base64)}'."
            );
#endif
        }
        else
        {
            Channel = ChannelFactory(peerChannelPublicKey, ref date);
            channelStorage.Add(Channel.GetChannelKey());

#if DEBUG
            logger?.Trace($"Channel '{Channel.GetChannelKey().ToString(BytesEncoding.Base64)}' created.");
#endif
        }

        return Channel;
    }
    private ClientChannel ChannelFactory(Hash peerChannelPublicKey, ref int date)
    {
        ClientChannel clientChannel = new(ourPublicKey, peerPublicKey, Keys, peerChannelPublicKey);
        PeerCreateDate = date;

        return clientChannel;
    }
    private static bool CheckDate(ref int date)
    {
        int offset = date - (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        return offset < DateWindow;
    }
    public void Dispose()
    {
        lock (_syncRoot)
        {
            if (!_isDisposed)
            {
                _isDisposed = true;
                Keys.Dispose();
                Reset();
            }
        }

        GC.SuppressFinalize(this);
    }
}