using NTon.Base.TLB.Currency;
using NTon.TonClient.TonCenter.V2;

namespace NTon.TonClient.TonCenter.Tests;

public static partial class AssertSchema
{
    public static void RawFullAccountState(RawFullAccountState schema)
    {
        Assert.Equal(new Grams(123456789), schema.Balance);
        Assert.NotNull(schema.ExtraCurrencies);
        Assert.Empty(schema.ExtraCurrencies);
        Assert.Equal(Boc, schema.Code);
        Assert.Equal(Boc, schema.Data);
        Assert.Null(schema.FrozenHash);
        Assert.Equal(1720860269U, schema.SyncUTime);
        Assert.Equal(TonCenterAccountState.Active, schema.State);
        Assert.True(schema.Suspended);
        BlockRaw(schema.BlockId);
        LastTransactionId(schema.LastTransactionId);
    }
}