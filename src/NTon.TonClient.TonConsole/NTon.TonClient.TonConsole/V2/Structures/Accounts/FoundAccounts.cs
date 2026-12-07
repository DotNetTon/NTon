using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/FoundAccounts</remarks>
internal readonly struct FoundAccounts
{
    [JsonPropertyName("addresses")]
    public IReadOnlyList<FoundAccount> List { get; init; }
}