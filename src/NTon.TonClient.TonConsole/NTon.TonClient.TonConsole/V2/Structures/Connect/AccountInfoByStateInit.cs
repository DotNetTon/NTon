using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Account info.
/// </summary>
/// <remarks>Schema name: #/components/schemas/AccountInfoByStateInit</remarks>
public readonly record struct AccountInfoByStateInit
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    [BytesJsonConverter<ByteArray>(BytesEncoding.Hex)]
    [JsonPropertyName("public_key")]
    public ByteArray PublicKey { get; init; }
}