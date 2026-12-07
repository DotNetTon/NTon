using NTon.Base.TLB.Currency;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void GaslessConfig(GaslessConfig schema)
    {
        Assert.Equal(Address, schema.RelayAddress);
        Assert.Single(schema.GasJettons);
        Assert.Equal(JettonAddress, schema.GasJettons[0].MasterId);
    }
    public static void SignRawParams(SignRawParams schema)
    {
        Assert.Equal(Address, schema.RelayAddress);
        Assert.Equal(new Coins(1000000), schema.Commission);
        Assert.Equal(Address, schema.From);
        Assert.Equal(1717397217U, schema.ValidUntil);
        Assert.Single(schema.Messages);
        SignRawMessage(schema.Messages[0]);
    }
    public static void SignRawMessage(SignRawMessage schema)
    {
        Assert.Equal(Address, schema.Address);
        Assert.Equal(new Coins(1000000), schema.Amount);
        Assert.Equal(Boc, schema.Payload);
        Assert.Equal(Boc, schema.StateInit);
    }
}