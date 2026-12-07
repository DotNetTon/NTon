using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct DecodedWalletV5
{
    [JsonPropertyName("raw_messages")]
    public IReadOnlyList<DecodedRawMessage> RawMessages { get; init; }

    [JsonPropertyName("valid_until")]
    public uint ValidUntil { get; init; }
}