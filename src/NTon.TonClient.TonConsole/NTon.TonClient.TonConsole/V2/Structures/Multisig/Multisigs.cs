using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Account's multisigs.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Multisigs</remarks>
internal readonly struct Multisigs
{
    [JsonPropertyName("multisigs")]
    public IReadOnlyList<Multisig> List { get; init; }
}