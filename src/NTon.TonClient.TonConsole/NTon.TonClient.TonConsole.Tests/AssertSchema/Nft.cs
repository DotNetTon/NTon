using System.Text.Json;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void NftCollection(TonApiNftCollection schema)
    {
        Assert.Equal(JettonAddress, schema.Address);
        Assert.Equal(1, schema.NextItemIndex);
        AccountAddress(schema.Owner);
        Assert.Equal(schema.RawCollectionContent, new byte[] { 0x12, 0x34, 0x56, 0x78, 0x90 });
        Assert.NotNull(schema.Metadata);
        AssertNftMetadata(schema.Metadata);
        Assert.NotNull(schema.Previews);
        Assert.Single(schema.Previews);
        ImagePreview(schema.Previews[0]);
        Assert.Single(schema.ApprovedBy);
        Assert.Equal(NftApprovedBy.GetGems, schema.ApprovedBy[0]);
    }
    public static void NftItem(TonApiNftItem? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(JettonWalletAddress, schema.Value.Address);
        Assert.Equal(58, schema.Value.Index);
        AccountAddress(schema.Value.Owner);
        Assert.NotNull(schema);
        Assert.Equal(new TonApiNftCollectionShort
        {
            Address = JettonWalletAddress,
            Name = "TON Diamonds",
            Description = "Best collection in TON network"
        }, schema.Value.Collection);
        Assert.True(schema.Value.Verified);
        AssertNftMetadata(schema.Value.Metadata);
        Sale(schema.Value.Sale);
        Assert.NotNull(schema.Value.Previews);
        Assert.Single(schema.Value.Previews);
        ImagePreview(schema.Value.Previews[0]);
        Assert.Equal(DomainName, schema.Value.Dns);
        Assert.False(schema.Value.IncludeCnft);
        Assert.Equal(TrustType.WhiteList, schema.Value.TrustType);
    }
    public static void Sale(TonApiSale? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(Address, schema.Value.Address);
        AccountAddress(schema.Value.Market);
        AccountAddress(schema.Value.Owner);
        Price(schema.Value.Price);
    }
    public static void ImagePreview(ImagePreview? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new ImagePreview
        {
            Resolution = "100x100",
            Url = "https://site.com/pic1.jpg"
        }, schema.Value);
    }
    private static void AssertNftMetadata(IReadOnlyDictionary<string, object?> metadata)
    {
        Assert.Equal(2, metadata.Count);

        JsonElement socialLinks = Assert.IsType<JsonElement>(metadata["social_links"]);
        Assert.Equal(JsonValueKind.Array, socialLinks.ValueKind);
        Assert.Empty(socialLinks.Deserialize<string[]>()!);

        JsonElement name = Assert.IsType<JsonElement>(metadata["name"]);
        Assert.Equal(JsonValueKind.String, name.ValueKind);
        Assert.Equal("name", name.Deserialize<string>());
    }
}