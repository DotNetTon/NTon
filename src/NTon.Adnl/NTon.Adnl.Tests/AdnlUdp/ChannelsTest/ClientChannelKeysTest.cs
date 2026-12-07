using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Crypto;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests.AdnlUdp;

public class ClientChannelKeysTest
{
    private static readonly AdnlEd25519KeyPair _keys = new(
        Convert.FromHexString("6E802C4A81CEFDC5BD6DAAFC50DA4AD9E9BD17C1ACD794D64B0CC4139D6A0DF8")
    );
    private static readonly PubED25519 _peerPublicKey = new() {
        Key = Hash.FromHex("02A63C4A239077E38794D0629613AB12A24AC34A585F259612E61C0ED04A171A")
    };
    private static readonly Hash _peerChannelPublicKey = Hash.FromHex("838135573C6A82A8BAB06E1FC68622743312BB5C208BBABA8AB45ED684AE6F18");
    private static readonly Hash _key1 = Hash.FromHex("5501706744D9704B441BFF5E88533CB6547AA4A1DFF5E6DB1FED70484302D652");
    private static readonly Hash _key2 = Hash.FromHex("52D602434870ED1FDBE6F5DFA1A47A54B63C53885EFF1B444B70D94467700155");

    [Fact]
    public void PeerKeyLessThanOurKey()
    {
        Hash outKey = Hash.FromHex("2CB658FA0612CE699D98C45DE9A059EEE3C1DF6F2F1F900CF02AF5BF979836A6");
        ClientChannel channel = new(
            new PubED25519 { Key = outKey },
            _peerPublicKey,
            _keys,
            _peerChannelPublicKey
        );

        Assert.Equal(_key1, channel.EncryptKey.Key);
        Assert.Equal(_key2, channel.DecryptKey.Key);
    }

    [Fact]
    public void PeerKeyGeatherThanOurKey()
    {
        Hash outKey = Hash.FromHex("A6F6820DD819DF5B57CAFF9ABBA001E37B930A3197133D7157EB1BDFAE3AE5AF");
        ClientChannel channel = new(
            new PubED25519 { Key = outKey },
            _peerPublicKey,
            _keys,
            _peerChannelPublicKey
        );

        Assert.Equal(_key1, channel.DecryptKey.Key);
        Assert.Equal(_key2, channel.EncryptKey.Key);
    }

    [Fact]
    public void PeerKeyEqualsOurKey()
    {
        ClientChannel channel = new(
            _peerPublicKey,
            _peerPublicKey,
            _keys,
            _peerChannelPublicKey
        );

        Assert.Equal(_key1, channel.DecryptKey.Key);
        Assert.Equal(_key1, channel.EncryptKey.Key);
    }
}