using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.TL;
using NTon.TL;

namespace NTon.Adnl.DHT.Tests.TLSchemas;

public class DhtValueTest
{
    private static readonly AdnlEd25519KeyPair Keys = new();
    private static readonly AddressList Data = new() { Addresses = [] };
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
        Data = Data.ToBytes(true)
    };

    [Fact]
    public void IsExpired()
    {
        Assert.False(_dhtValue.IsExpired);

        DhtValue value = _dhtValue with
        {
            TTL = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds()
        };

        Assert.False(value.IsExpired);
    }

    [Fact]
    public void GetDataSchema()
    {
        AddressList data = _dhtValue.GetDataAsSchema<AddressList>();

        Assert.Equal(Data, data);
    }

    [Fact]
    public void GetDataSchemaInvalidCast()
    {
        Assert.Throws<TLReaderException>(_dhtValue.GetDataAsSchema<DhtPong>);

        _dhtValue.GetDataAsSchema<AddressList>();
        Assert.Throws<InvalidCastException>(_dhtValue.GetDataAsSchema<DhtPong>);
    }

    [Fact]
    public void Sign()
    {
        Assert.True(_dhtValue.KeyDescription.Signature.IsEmpty);
        Assert.True(_dhtValue.Signature.IsEmpty);

        _dhtValue.Sign(Keys);

        Assert.True(_dhtValue.KeyDescription.Signature.IsEmpty);
        Assert.False(_dhtValue.Signature.IsEmpty);
        Assert.True(_dhtValue.VerifySign());
    }

    [Fact]
    public void InvalidSignature()
    {
        AdnlEd25519KeyPair anotherKeys = new();

        _dhtValue.Sign(anotherKeys);

        Assert.False(_dhtValue.Signature.IsEmpty);
        Assert.False(_dhtValue.VerifySign());
    }

    [Fact]
    public void UpdateRuleDisallow()
    {
        DhtValue value = _dhtValue with { };

        Assert.True(value.KeyDescription.IsValid);
        Assert.False(value.KeyDescription.UpdateRule.CheckValue(ref value));
    }

    [Fact]
    public void DontCloneData()
    {
        Hash schemaHash = _dhtValue.GetHash();
        DhtValue schemaClone = _dhtValue with { Data = ByteArray.Empty };
        Hash schemaCloneHash = schemaClone.GetHash();

        Assert.NotEqual(schemaClone, _dhtValue);
        Assert.NotEqual(schemaCloneHash, schemaHash);
        Assert.NotEqual(schemaClone.Data, _dhtValue.Data);
    }

    [Fact]
    public void CreateSigned()
    {
        DhtValue value = DhtValue.CreateSigned(
            Keys,
            ByteArray.Empty,
            DhtValue.MaxTTL,
            DhtKey.NameAddress
        );

        Assert.True(value.TTL > DateTimeOffset.UtcNow.ToUnixTimeSeconds() + DhtValue.MaxTTL - 1);
        Assert.False(value.KeyDescription.Signature.IsEmpty);
        Assert.False(value.Signature.IsEmpty);
        Assert.True(value.KeyDescription.VerifySign());
        Assert.True(value.VerifySign());
        Assert.True(value.KeyDescription.UpdateRule.CheckValue(ref value));
    }
}