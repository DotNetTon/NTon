using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A list of jettons.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Jettons</remarks>
internal readonly struct Jettons
{
    [JsonPropertyName("jettons")]
    public IReadOnlyList<JettonInfo> List { get; init; }
}