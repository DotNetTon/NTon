using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A domain bids.
/// </summary>
/// <remarks>Schema name: #/components/schemas/DomainBids</remarks>
internal readonly struct DomainBids
{
    [JsonPropertyName("data")]
    public IReadOnlyList<DomainBid> List { get; init; }
}