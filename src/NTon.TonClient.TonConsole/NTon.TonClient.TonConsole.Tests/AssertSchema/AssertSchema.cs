using NTon.Base.TLB.Currency;
using NTon.Crypto.Ed25519;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static Address Address { get; } = Address.FromString("0:DA6B1B6663A0E4D18CC8574CCD9DB5296E367DD9324706F3BBD9EB1CD2CAF0BF");
    public static Address JettonAddress { get; } = Address.FromString("0:0BB5A9F69043EEBDDA5AD2E946EB953242BD8F603FE795D90698CEEC6BFC60A0");
    public static Address JettonWalletAddress { get; } = Address.FromString("0:E93E7D444180608B8520C00DC664383A387356FB6E16FDDF99DBE5E1415A574B");
    public static Hash EventId { get; } = Hash.FromHex("E8B0E3FEE4A26BD2317AC1F9952FCDC87DC08FDB617656B5202416323337372E");
    public static Ed25519Signature Signature { get; } = Ed25519Signature.FromHex(
        "E8B0E3FEE4A26BD2317AC1F9952FCDC87DC08FDB617656B5202416323337372EE8B0E3FEE4A26BD2317AC1F9952FCDC87DC08FDB617656B5202416323337372E"
    );
    public static string DomainName => "crypto.ton";
    public static ByteArray Boc { get; } = ByteArray.FromHex("B5EE9C72010101010002000000");
    public static void Account(TonApiAccount schema)
    {
        Assert.Equal(Address, schema.Address);
        Assert.Equal(new Grams(123456789), schema.Balance);

        Assert.NotNull(schema.ExtraBalance);
        Assert.Single(schema.ExtraBalance);
        ExtraCurrency(schema.ExtraBalance[0]);

        Assert.NotNull(schema.CurrenciesBalance);
        Assert.Equal(2, schema.CurrenciesBalance.Count);
        Assert.Equal(new Coins(1), schema.CurrenciesBalance["USD"]);
        Assert.Equal(new Coins(1000), schema.CurrenciesBalance["IDR"]);

        Assert.Equal(1720860269U, schema.LastActivity);
        Assert.Equal(TonApiAccountStatus.Active, schema.Status);

        Assert.NotNull(schema.Interfaces);
        Assert.Single(schema.Interfaces);
        Assert.Equal("nft_sale", schema.Interfaces[0]);

        Assert.Equal("Ton foundation", schema.Name);
        Assert.True(schema.IsScam);
        Assert.Equal("https://ton.org/logo.png", schema.Icon);
        Assert.True(schema.MemoRequired);

        Assert.Single(schema.GetMethods);
        Assert.Equal("get_item_data", schema.GetMethods[0]);

        Assert.True(schema.IsSuspended);
        Assert.True(schema.IsWallet);
    }
    public static void AccountAddress(TonApiAccountAddress? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new TonApiAccountAddress
        {
            Address = Address,
            Name = "Ton foundation",
            IsScam = true,
            Icon = "https://ton.org/logo.png",
            IsWallet = true
        }, schema);
    }
    public static void EncryptedComment(TonApiEncryptedComment? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal("simple", schema.Value.EncryptionType);
        Assert.Equal("A6A0BD6608672B...CE3AF8DB", schema.Value.CipherText);
    }
    public static void Refund(TonApiRefund? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(TonApiRefundType.DnsTon, schema.Value.Type);
        Assert.Equal(Address, schema.Value.Origin);
    }
    public static void Price(TonApiPrice? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal("TON", schema.Value.TokenName);
        Assert.Equal(new Coins(123000000000), schema.Value.Value);
    }
    public static void Subscription(Subscription schema)
    {
        Assert.Equal(new Subscription
        {
            Address = Address,
            WalletAddress = JettonAddress,
            BeneficiaryAddress = JettonWalletAddress,
            Amount = new Grams(1000000000),
            Period = 2592000,
            StartTime = 1653996832,
            Timeout = 10800,
            LastPaymentTime = 1653996834,
            LastRequestTime = 0,
            SubscriptionId = 217477,
            FailedAttempts = 0
        }, schema);
    }
    public static void FoundAccount(FoundAccount schema)
    {
        Assert.Equal(new FoundAccount
        {
            Address = Address,
            Name = "blah_blah.ton",
            Preview = "https://cache.tonapi.io/images/media.jpg",
            Trust = TrustType.WhiteList
        }, schema);
    }
}