using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A list of accounts.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Accounts</remarks>
internal readonly struct Accounts
{
    [JsonPropertyName("accounts")]
    public IReadOnlyList<TonApiAccount> List { get; init; }
}