using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A LiteServer time.
/// </summary>
internal readonly struct LiteServerTime
{
    [JsonPropertyName("time")]
    public uint Time { get; init; }
}