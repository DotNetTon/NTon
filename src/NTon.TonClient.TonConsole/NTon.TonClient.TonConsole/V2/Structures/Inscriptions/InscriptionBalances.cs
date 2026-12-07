using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An account inscriptions.
/// </summary>
/// <remarks>Schema name: #/components/schemas/InscriptionBalances</remarks>
internal readonly struct InscriptionBalances
{
    [JsonPropertyName("inscriptions")]
    public IReadOnlyList<InscriptionBalance> List { get; init; }
}