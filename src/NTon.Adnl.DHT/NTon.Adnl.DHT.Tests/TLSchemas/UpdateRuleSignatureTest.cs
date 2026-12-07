using System.Security.Cryptography;
using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT.Tests.TLSchemas;

public class UpdateRuleSignatureTest
{
    private static readonly AdnlEd25519KeyPair Keys = new();
    private readonly DhtValue _dhtValue = new()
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
            UpdateRule = DhtUpdateRuleSignature.Instance
        },
        TTL = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + DhtValue.MaxTTL,
        Data = ByteArray.Empty
    };

    [Fact]
    public void IsValid()
    {
        DhtValue value = _dhtValue with { };

        value.KeyDescription.Sign(Keys);
        value.Sign(Keys);

        Assert.Equal(value.Id, value.KeyDescription.Id);
        Assert.True(value.KeyDescription.IsValid);
        Assert.True(value.KeyDescription.VerifySign());
        Assert.True(value.VerifySign());
        Assert.True(DhtUpdateRuleSignature.Instance.CheckValue(ref value));
    }

    [Fact]
    public void DifferentPublicKeys()
    {
        AdnlEd25519KeyPair anotherKeys = new();
        DhtValue value = _dhtValue with
        {
            KeyDescription = _dhtValue.KeyDescription with
            {
                Id = anotherKeys.PublicKey,
                Key = _dhtValue.KeyDescription.Key with
                {
                    Id = anotherKeys.PublicKey.GetHash()
                }
            }
        };
        value.KeyDescription.Sign(anotherKeys);
        value.Sign(Keys);

        Assert.True(value.KeyDescription.IsValid);
        Assert.True(value.KeyDescription.VerifySign());
        Assert.True(value.VerifySign());
        Assert.False(DhtUpdateRuleSignature.Instance.CheckValue(ref value));
    }

    [Fact]
    public void KeyDescriptionSignatureIsEmpty()
    {
        DhtValue value = _dhtValue with { };
        value.Sign(Keys);

        Assert.True(value.KeyDescription.IsValid);
        Assert.True(value.KeyDescription.Signature.IsEmpty);
        Assert.True(value.VerifySign());
        Assert.False(DhtUpdateRuleSignature.Instance.CheckValue(ref value));
    }

    [Fact]
    public void KeyDescriptionSignatureIsInvalid()
    {
        AdnlEd25519KeyPair anotherKeys = new();
        DhtValue value = _dhtValue with { };

        value.KeyDescription.Sign(anotherKeys);
        value.Sign(Keys);

        Assert.True(value.KeyDescription.IsValid);
        Assert.False(value.KeyDescription.VerifySign());
        Assert.True(value.VerifySign());
        Assert.False(DhtUpdateRuleSignature.Instance.CheckValue(ref value));
    }

    [Fact]
    public void ValueSignatureIsEmpty()
    {
        DhtValue value = _dhtValue with { };
        value.KeyDescription.Sign(Keys);

        Assert.True(value.KeyDescription.IsValid);
        Assert.True(value.Signature.IsEmpty);
        Assert.True(value.KeyDescription.VerifySign());
        Assert.False(DhtUpdateRuleSignature.Instance.CheckValue(ref value));
    }

    [Fact]
    public void ValueSignatureIsInvalid()
    {
        AdnlEd25519KeyPair anotherKeys = new();
        DhtValue value = _dhtValue with { };

        value.KeyDescription.Sign(Keys);
        value.Sign(anotherKeys);

        Assert.True(value.KeyDescription.IsValid);
        Assert.True(value.KeyDescription.VerifySign());
        Assert.False(value.VerifySign());
        Assert.False(DhtUpdateRuleSignature.Instance.CheckValue(ref value));
    }

    [Fact]
    public void UpdateValueGreaterTtl()
    {
        DhtValue value = _dhtValue with { TTL = _dhtValue.TTL + 1 };

        Assert.True(_dhtValue.TTL < value.TTL);
        Assert.True(_dhtValue.KeyDescription.UpdateRule.UpdateValue(_dhtValue, ref value));
    }

    [Fact]
    public void UpdateValueLessTtl()
    {
        DhtValue value = _dhtValue with { TTL = _dhtValue.TTL - 1 };

        Assert.True(_dhtValue.TTL > value.TTL);
        Assert.False(_dhtValue.KeyDescription.UpdateRule.UpdateValue(_dhtValue, ref value));
    }

    [Fact]
    public void UpdateValueSameTtlAndDifferentData()
    {
        DhtValue value = _dhtValue with { Data = RandomNumberGenerator.GetBytes(8) };

        Assert.Equal(_dhtValue.TTL, value.TTL);
        Assert.NotEqual(_dhtValue.Data, value.Data);
        Assert.True(_dhtValue.KeyDescription.UpdateRule.UpdateValue(_dhtValue, ref value));
    }

    [Fact]
    public void UpdateValueSameTtlAndData()
    {
        DhtValue value = _dhtValue with { };

        Assert.Equal(_dhtValue.TTL, value.TTL);
        Assert.Equal(_dhtValue.Data, value.Data);
        Assert.False(_dhtValue.KeyDescription.UpdateRule.UpdateValue(_dhtValue, ref value));
    }
}