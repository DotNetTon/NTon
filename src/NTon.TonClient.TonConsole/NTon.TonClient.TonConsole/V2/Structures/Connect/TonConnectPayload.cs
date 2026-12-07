using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A TON connect payload.
/// </summary>
internal readonly struct TonConnectPayload
{
    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("payload")]
    public ByteArray Payload { get; init; }
}