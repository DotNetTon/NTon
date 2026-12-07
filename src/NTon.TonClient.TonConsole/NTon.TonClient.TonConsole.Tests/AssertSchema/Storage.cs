using NTon.Base.TLB.Currency;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void StorageProvider(StorageProvider schema)
    {
        Assert.Equal(Address, schema.Address);
        Assert.True(schema.AcceptNewContracts);
        Assert.Equal(new Grams(50000000), schema.RatePerMbDay);
        Assert.Equal(604800, schema.MaxSpan);
        Assert.Equal(64UL, schema.MinimalFileSize);
        Assert.Equal(10485760UL, schema.MaximalFileSize);
    }
}