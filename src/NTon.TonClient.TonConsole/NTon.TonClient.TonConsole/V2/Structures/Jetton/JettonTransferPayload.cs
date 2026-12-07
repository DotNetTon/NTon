using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A Jetton's custom payload.
/// </summary>
/// <remarks>Schema name: #/components/schemas/JettonTransferPayload</remarks>
public readonly record struct JettonTransferPayload
{
    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("custom_payload")]
    public ByteArray CustomPayload { get; init; }

    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("state_init")]
    public ByteArray StateInit { get; init; }
}