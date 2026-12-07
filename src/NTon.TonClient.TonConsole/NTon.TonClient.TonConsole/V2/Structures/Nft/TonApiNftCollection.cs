using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A NFT collection.
/// </summary>
/// <remarks>Schema name: #/components/schemas/NftCollection</remarks>
public readonly record struct TonApiNftCollection
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [JsonPropertyName("approved_by")]
    public IReadOnlyList<NftApprovedBy> ApprovedBy { get; init; }

    [JsonPropertyName("metadata")]
    public IReadOnlyDictionary<string, object?>? Metadata { get; init; }

    [JsonPropertyName("next_item_index")]
    public long NextItemIndex { get; init; }

    [JsonPropertyName("owner")]
    public TonApiAccountAddress? Owner { get; init; }

    [JsonPropertyName("previews")]
    public IReadOnlyList<ImagePreview>? Previews { get; init; }

    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("raw_collection_content")]
    public ByteArray RawCollectionContent { get; init; }
}