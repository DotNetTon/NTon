using System.Security.Cryptography;
using NTon.Adnl.Crypto;
using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT.Tests.DataBase;

public class StoreValueTest : DataBaseTest
{
    private static readonly AdnlEd25519KeyPair Keys = new();
    private readonly DhtUpdateRuleMock _updateRule = new();
    private readonly DhtValue _dhtValue;
    public StoreValueTest()
    {
        _dhtValue = new()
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
                UpdateRule = _updateRule
            },
            TTL = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + DhtValue.MaxTTL,
            Data = ByteArray.Empty
        };
    }

    [Fact]
    public void StoreSuccess()
    {
        _updateRule.OnCheckValue = true;

        Assert.True(DhtServer.DataBase.Store(_dhtValue));
        Assert.Equal(1, _updateRule.CheckValueCounter);
        Driver.Verify(x => x.AddValue(_dhtValue));
    }

    [Fact]
    public void TooBigTtl()
    {
        DhtValue value = _dhtValue with
        {
            TTL = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() + DhtValue.MaxTTLWithWindow + 1
        };

        Assert.False(value.IsExpired);
        Assert.False(DhtServer.DataBase.Store(value));
    }

    [Fact]
    public void Expired()
    {
        DhtValue value = _dhtValue with
        {
            TTL = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds() - 1
        };

        Assert.True(value.IsExpired);
        Assert.False(DhtServer.DataBase.Store(value));
    }

    [Fact]
    public void TooBigData()
    {
        DhtValue value = _dhtValue with
        {
            Data = RandomNumberGenerator.GetBytes(DhtValue.MaxDataSize + 1)
        };

        Assert.False(value.IsExpired);
        Assert.False(DhtServer.DataBase.Store(value));
    }

    [Fact]
    public void FailedCheckUpdateRule()
    {
        Assert.False(DhtServer.DataBase.Store(_dhtValue));
        Assert.Equal(1, _updateRule.CheckValueCounter);
    }

    [Fact]
    public void UpdateValueSkipClone()
    {
        StoreSuccess();

        Assert.True(DhtServer.DataBase.Store(_dhtValue));
        Assert.Equal(1, _updateRule.CheckValueCounter);
    }

    [Fact]
    public void UpdateValueSkip()
    {
        StoreSuccess();

        DhtValue value = _dhtValue with { TTL = _dhtValue.TTL + 1 };

        _updateRule.OnUpdateValue = false;

        Assert.True(DhtServer.DataBase.Store(value));
        Assert.Equal(1, _updateRule.CheckValueCounter);
        Assert.Equal(1, _updateRule.UpdateValueCounter);
    }

    [Fact]
    public void UpdateValueDifferentRules()
    {
        StoreSuccess();

        DhtValue value = _dhtValue with
        {
            KeyDescription = _dhtValue.KeyDescription with
            {
                UpdateRule = DhtUpdateRuleAnybody.Instance
            }
        };

        _updateRule.OnUpdateValue = true;

        Assert.True(DhtServer.DataBase.Store(value));
        Assert.Equal(0, _updateRule.CheckValueCounter);
        Assert.Equal(0, _updateRule.UpdateValueCounter);
    }

    [Fact]
    public void UpdateValue()
    {
        StoreSuccess();

        DhtValue value = _dhtValue with { TTL = _dhtValue.TTL + 1 };

        _updateRule.OnUpdateValue = true;

        Assert.True(DhtServer.DataBase.Store(value));
        Assert.Equal(1, _updateRule.CheckValueCounter);
        Assert.Equal(1, _updateRule.UpdateValueCounter);
        Driver.Verify(x => x.UpdateValue(_dhtValue, value));
    }
    protected override async ValueTask DisposeAsyncCore()
    {
        await base.DisposeAsyncCore().ConfigureAwait(false);

        _updateRule.VerifyNoOtherCalls();
    }
}