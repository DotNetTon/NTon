using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/JettonsBalances</remarks>
internal readonly struct JettonsBalances
{
    [JsonPropertyName("balances")]
    public IReadOnlyList<JettonBalance> List { get; init; }
}