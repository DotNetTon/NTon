using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/TraceIDs</remarks>
internal readonly struct TraceIDs
{
    [JsonPropertyName("traces")]
    public IReadOnlyList<TraceID> List { get; init; }
}