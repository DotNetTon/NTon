using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.DHT.Tests.TLSchemas;

public class DhtKeyDescriptionTest
{
    private static readonly AdnlEd25519KeyPair Keys = new();
    private readonly DhtKeyDescription _keyDescription = new()
    {
        Id = Keys.PublicKey,
        Key = new()
        {
            Id = Keys.PublicKey.GetHash(),
            Name = DhtKey.NameAddress
        },
        UpdateRule = DhtUpdateRuleSignature.Instance
    };

    [Fact]
    public void KeyHashMismatch()
    {
        DhtKeyDescription keyDescription = _keyDescription with
        {
            Id = new PubED25519 { Key = Hash.CreateRandom() }
        };

        Assert.False(keyDescription.IsValid);
    }

    [Fact]
    public void KeyHashEquals()
    {
        Assert.Equal(_keyDescription.Id.GetHash(), _keyDescription.Key.Id);
        Assert.True(_keyDescription.IsValid);
    }

    [Fact]
    public void Sign()
    {
        _keyDescription.Sign(Keys);

        Assert.True(_keyDescription.IsValid);
        Assert.False(_keyDescription.Signature.IsEmpty);
        Assert.True(_keyDescription.VerifySign());
    }

    [Fact]
    public void InvalidSignature()
    {
        AdnlEd25519KeyPair anotherKeys = new();
        _keyDescription.Sign(anotherKeys);

        Assert.True(_keyDescription.IsValid);
        Assert.False(_keyDescription.Signature.IsEmpty);
        Assert.False(_keyDescription.VerifySign());
    }
}