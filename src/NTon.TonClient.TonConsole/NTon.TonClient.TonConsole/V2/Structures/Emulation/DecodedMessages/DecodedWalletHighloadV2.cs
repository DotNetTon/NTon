using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct DecodedWalletHighloadV2
{
    [JsonPropertyName("bounded_query_id")]
    public ulong BoundedQueryId { get; init; }

    [JsonPropertyName("raw_messages")]
    public IReadOnlyList<DecodedRawMessage> RawMessages { get; init; }

    [JsonPropertyName("subwallet_id")]
    public uint SubWalletId { get; init; }
}