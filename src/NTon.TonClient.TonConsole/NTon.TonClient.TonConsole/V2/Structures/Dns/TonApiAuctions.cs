using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Auctions.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Auctions</remarks>
public readonly record struct TonApiAuctions
{
    [JsonPropertyName("data")]
    public IReadOnlyList<TonApiAuction> List { get; init; }

    [JsonPropertyName("total")]
    public uint Total { get; init; }
}