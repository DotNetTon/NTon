using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Account NFT items.
/// </summary>
/// <remarks>Schema name: #/components/schemas/NftItems</remarks>
internal readonly struct NftItems
{
    [JsonPropertyName("nft_items")]
    public IReadOnlyList<TonApiNftItem> List { get; init; }
}