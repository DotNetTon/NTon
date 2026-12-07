using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A trace.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Trace</remarks>
public readonly record struct Trace
{
    [JsonPropertyName("children")]
    public IReadOnlyList<Trace>? Children { get; init; }

    [JsonPropertyName("emulated")]
    public bool? Emulated { get; init; }

    [JsonPropertyName("interfaces")]
    public IReadOnlyList<string> Interfaces { get; init; }

    [JsonPropertyName("transaction")]
    public TonApiTransaction Transaction { get; init; }
}