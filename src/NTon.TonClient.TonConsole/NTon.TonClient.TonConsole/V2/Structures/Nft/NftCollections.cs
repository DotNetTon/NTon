using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// NFT collections.
/// </summary>
/// <remarks>Schema name: #/components/schemas/NftCollections</remarks>
internal readonly struct NftCollections
{
    [JsonPropertyName("nft_collections")]
    public IReadOnlyList<TonApiNftCollection> List { get; init; }
}