using NTon.Base.TLB.Currency;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void JettonBalance(JettonBalance schema)
    {
        Assert.Equal(new Coins(597968399), schema.Balance);

        TokenRates(schema.Price);
        AccountAddress(schema.WalletAddress);
        JettonPreview(schema.Jetton);

        Assert.Equal(2, schema.Extensions.Count);
        Assert.Equal("custom_payload", schema.Extensions[0]);
        Assert.Equal("non_transferable", schema.Extensions[1]);

        Assert.Equal(new JettonLock
        {
            Amount = 597968399,
            Till = 1678223064
        }, schema.Lock);
    }
    public static void JettonPreview(JettonPreview schema)
    {
        Assert.Equal(new JettonPreview
        {
            Address = JettonAddress,
            Name = "Wrapped TON",
            Symbol = "WTON",
            Decimals = 9,
            Image = "https://cache.tonapi.io/images/jetton.jpg",
            Verification = JettonVerificationType.WhiteList,
            CustomPayloadApiUri = "string",
            Score = 1073741824
        }, schema);
    }
    public static void JettonPreview(JettonPreview? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new JettonPreview
        {
            Address = JettonAddress,
            Name = "Wrapped TON",
            Symbol = "WTON",
            Decimals = 9,
            Image = "https://cache.tonapi.io/images/jetton.jpg",
            Verification = JettonVerificationType.WhiteList,
            CustomPayloadApiUri = "string",
            Score = 1073741824
        }, schema);
    }
    public static void JettonQuantity(JettonQuantity schema)
    {
        Assert.Equal(new Coins(597968399), schema.Quantity);
        AccountAddress(schema.WalletAddress);
        JettonPreview(schema.Jetton);
    }
    public static void JettonInfo(JettonInfo schema)
    {
        Assert.True(schema.Mintable);
        Assert.Equal(new Coins(5887105890579978), schema.TotalSupply);
        AccountAddress(schema.Admin);
        JettonMetadata(schema.Metadata);
        Assert.Equal("https://cache.tonapi.io/images/jetton.jpg", schema.Preview);
        Assert.Equal(JettonVerificationType.WhiteList, schema.Verification);
        Assert.Equal(2000U, schema.HoldersCount);
    }
    public static void JettonMetadata(JettonMetadata schema)
    {
        Assert.Equal(JettonAddress, schema.Address);
        Assert.Equal("Wrapped TON", schema.Name);
        Assert.Equal("WTON", schema.Symbol);
        Assert.Equal(9, schema.Decimals);
        Assert.Equal("https://bitcoincash-example.github.io/website/logo.png", schema.Image);
        Assert.Equal("Wrapped Toncoin", schema.Description);
        Assert.NotNull(schema.Social);
        Assert.Equal(2, schema.Social.Count);
        Assert.Equal("https://t.me/durov_coin", schema.Social[0]);
        Assert.Equal("https://twitter.com/durov_coin", schema.Social[1]);
        Assert.NotNull(schema.Websites);
        Assert.Equal(2, schema.Websites.Count);
        Assert.Equal("https://durov.coin", schema.Websites[0]);
        Assert.Equal("ton://durov-coin.ton", schema.Websites[1]);
        Assert.NotNull(schema.Catalogs);
        Assert.Equal(2, schema.Catalogs.Count);
        Assert.Equal("https://coinmarketcap.com/currencies/drv/", schema.Catalogs[0]);
        Assert.Equal("https://www.coingecko.com/en/coins/durov", schema.Catalogs[1]);
        Assert.Equal("https://claim-api.tonapi.io/jettons/TESTMINT", schema.CustomPayloadApiUri);
    }
    public static void JettonHolder(JettonHolder schema)
    {
        Assert.Equal(Address, schema.Address);
        AccountAddress(schema.Owner);
        Assert.Equal(new Coins(168856200518084), schema.Balance);
    }
    public static void JettonTransferPayload(JettonTransferPayload schema)
    {
        Assert.Equal(Boc, schema.CustomPayload);
        Assert.Equal(Boc, schema.StateInit);
    }
}