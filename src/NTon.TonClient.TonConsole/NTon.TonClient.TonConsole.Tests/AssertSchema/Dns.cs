using NTon.Base.TLB.Currency;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void DomainInfo(DomainInfo schema)
    {
        Assert.Equal(DomainName, schema.Name);
        Assert.Equal(1678275313U, schema.ExpiringAt);
        NftItem(schema.Item);
    }
    public static void DnsRecord(DnsRecord schema)
    {
        WalletDns(schema.Wallet);
        Assert.Equal(Address, schema.NextResolver);
        Assert.Single(schema.Sites);
        Assert.Equal("http://12234.ton", schema.Sites[0]);
        Assert.Equal(EventId, schema.Storage);
    }
    public static void WalletDns(WalletDns? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(Address, schema.Value.Address);
        AccountAddress(schema.Value.Account);
        Assert.True(schema.Value.IsWallet);
        Assert.True(schema.Value.HasMethodPubkey);
        Assert.True(schema.Value.HasMethodSeqNo);
        Assert.Single(schema.Value.Names);
        Assert.Equal("name", schema.Value.Names[0]);
    }
    public static void DomainBid(DomainBid schema)
    {
        Assert.False(schema.Success);
        Assert.Equal(new Grams(1660050553), schema.Value);
        Assert.Equal(1660050553U, schema.TxTime);
        Assert.Equal(EventId, schema.TxHash);
        AccountAddress(schema.Bidder);
    }
    public static void Auctions(TonApiAuctions schema)
    {
        Assert.Single(schema.List);
        Assert.Equal(1660050553U, schema.Total);
        Auction(schema.List[0]);
    }
    public static void Auction(TonApiAuction schema)
    {
        Assert.Equal(DomainName, schema.Domain);
        Assert.Equal(Address, schema.Owner);
        Assert.Equal(1660050553U, schema.Price);
        Assert.Equal(1660050553U, schema.Bids);
        Assert.Equal(1660050553U, schema.Date);
    }
    public static void DnsExpiringItem(DnsExpiringItem schema)
    {
        NftItem(schema.DnsItem);
        Assert.Equal(1678275313U, schema.ExpiringAt);
        Assert.Equal("blah_blah.ton", schema.Name);
    }
}