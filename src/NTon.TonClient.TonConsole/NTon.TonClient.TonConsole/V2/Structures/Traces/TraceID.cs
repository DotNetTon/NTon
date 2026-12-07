using System.Text.Json.Serialization;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A trade ID.
/// </summary>
/// <remarks>Schema name: #/components/schemas/TraceID</remarks>
public readonly record struct TraceID
{
    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("id")]
    public Hash Id { get; init; }

    [JsonPropertyName("utime")]
    public ulong Utime { get; init; }
}