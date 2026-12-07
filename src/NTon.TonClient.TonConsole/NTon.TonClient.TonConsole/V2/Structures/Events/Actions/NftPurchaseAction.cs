using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/NftPurchaseAction</remarks>
public readonly record struct NftPurchaseAction
{
    [JsonPropertyName("amount")]
    public TonApiPrice Amount { get; init; }

    [JsonPropertyName("auction_type")]
    public TonApiAuctionType AuctionType { get; init; }

    [JsonPropertyName("buyer")]
    public TonApiAccountAddress Buyer { get; init; }

    [JsonPropertyName("nft")]
    public TonApiNftItem Nft { get; init; }

    [JsonPropertyName("seller")]
    public TonApiAccountAddress Seller { get; init; }
}