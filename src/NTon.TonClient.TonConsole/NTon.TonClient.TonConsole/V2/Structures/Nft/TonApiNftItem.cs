using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A NFT item.
/// </summary>
/// <remarks>Schema name: #/components/schemas/NftItem</remarks>
public readonly record struct TonApiNftItem
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("collection")]
    public TonApiNftCollectionShort? Collection { get; init; }

    [JsonPropertyName("dns")]
    public string? Dns { get; init; }

    [JsonPropertyName("include_cnft")]
    public bool? IncludeCnft { get; init; }

    [JsonPropertyName("index")]
    public long Index { get; init; }

    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, object?> Metadata { get; init; }

    [JsonPropertyName("owner")]
    public TonApiAccountAddress? Owner { get; init; }

    [JsonPropertyName("previews")]
    public IReadOnlyList<ImagePreview>? Previews { get; init; }

    [JsonPropertyName("sale")]
    public TonApiSale? Sale { get; init; }

    [JsonPropertyName("trust")]
    public TrustType TrustType { get; init; }

    /// <summary>
    /// Collection master contract confirmed that this item is part of collection.
    /// </summary>
    [JsonPropertyName("verified")]
    public bool Verified { get; init; }
}