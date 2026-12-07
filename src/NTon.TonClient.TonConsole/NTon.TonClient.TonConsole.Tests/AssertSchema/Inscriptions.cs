using NTon.Base.TLB.Currency;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void InscriptionBalance(InscriptionBalance schema)
    {
        Assert.Equal(InscriptionType.Ton20, schema.Type);
        Assert.Equal("nano", schema.Ticker);
        Assert.Equal(new Coins(1000000000), schema.Balance);
        Assert.Equal(9, schema.Decimals);
    }
    public static void InscriptionOpTemplate(InscriptionOpTemplate schema)
    {
        Assert.Equal("comment", schema.Comment);
        Assert.Equal(Address, schema.Destination);
    }
}