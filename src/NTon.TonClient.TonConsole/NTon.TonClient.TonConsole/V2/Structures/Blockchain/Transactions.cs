using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A list of blockchain transactions.
/// </summary>
/// <remarks>Schema name: #/components/schemas/Transactions</remarks>
internal readonly struct Transactions
{
    [JsonPropertyName("transactions")]
    public IReadOnlyList<TonApiTransaction> List { get; init; }
}