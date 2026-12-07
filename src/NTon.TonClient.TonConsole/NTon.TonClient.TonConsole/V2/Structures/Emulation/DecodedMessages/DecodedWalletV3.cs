using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct DecodedWalletV3
{
    [JsonPropertyName("raw_messages")]
    public IReadOnlyList<DecodedRawMessage> RawMessages { get; init; }

    [JsonPropertyName("seqno")]
    public uint SeqNo { get; init; }

    [JsonPropertyName("subwallet_id")]
    public uint SubWalletId { get; init; }

    [JsonPropertyName("valid_until")]
    public uint ValidUntil { get; init; }
}