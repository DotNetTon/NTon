using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/AuctionBidAction</remarks>
public readonly record struct AuctionBidAction
{
    [JsonPropertyName("amount")]
    public TonApiPrice Amount { get; init; }

    [JsonPropertyName("auction")]
    public TonApiAccountAddress Auction { get; init; }

    [JsonPropertyName("auction_type")]
    public TonApiAuctionType AuctionType { get; init; }

    [JsonPropertyName("bidder")]
    public TonApiAccountAddress Bidder { get; init; }

    [JsonPropertyName("nft")]
    public TonApiNftItem? Nft { get; init; }
}