using System.Security.Cryptography;
using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;
using NTon.Crypto.Ed25519;

namespace NTon.Adnl.DHT.Tests.TLSchemas;

public class UpdateRuleAnybodyTest
{
    private static readonly AdnlEd25519KeyPair Keys = new();
    private static readonly DhtValue DhtValue = new()
    {
        Id = Keys.PublicKey,
        KeyDescription = new()
        {
            Id = Keys.PublicKey,
            Key = new()
            {
                Id = Keys.PublicKey.GetHash(),
                Name = DhtKey.NameAddress
            },
            UpdateRule = DhtUpdateRuleAnybody.Instance
        },
        TTL = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + 1000,
        Data = ByteArray.Empty
    };

    [Fact]
    public void SignatureIsEmpty()
    {
        DhtValue value = DhtValue with { };

        Assert.True(DhtValue.KeyDescription.IsValid);
        Assert.True(DhtUpdateRuleAnybody.Instance.CheckValue(ref value));
    }

    [Fact]
    public void SignatureIsNotEmpty()
    {
        DhtValue value = DhtValue with
        {
            Signature = new(RandomNumberGenerator.GetBytes(Ed25519Signature.BytesSize))
        };

        Assert.True(DhtValue.KeyDescription.IsValid);
        Assert.False(DhtUpdateRuleAnybody.Instance.CheckValue(ref value));
    }

    [Fact]
    public void UpdateValue()
    {
        DhtValue value = DhtValue with { };

        Assert.True(DhtUpdateRuleAnybody.Instance.UpdateValue(DhtValue, ref value));
    }
}