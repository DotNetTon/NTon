using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An auction.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Auction</remarks>
public readonly record struct TonApiAuction
{
    /// <summary>
    /// The number of bids fot this auction.
    /// </summary>
    [JsonPropertyName("bids")]
    public uint Bids { get; init; }

    [JsonPropertyName("date")]
    public uint Date { get; init; }

    [JsonPropertyName("domain")]
    public string Domain { get; init; }

    [JsonPropertyName("owner")]
    public Address Owner { get; init; }

    [JsonPropertyName("price")]
    public Grams Price { get; init; }
}