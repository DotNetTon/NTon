using NTon.Base.TLB.Currency;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void ExtraCurrency(ExtraCurrency schema)
    {
        Assert.Equal(new Coins(1000000000), schema.Amount);
        EcPreview(schema.Preview);
    }
    public static void EcPreview(EcPreview schema)
    {
        Assert.Equal(new EcPreview
        {
            Id = 239,
            Symbol = "FMS",
            Decimals = 5,
            Image = "https://cache.tonapi.io/images/extra.jpg"
        }, schema);
    }
}