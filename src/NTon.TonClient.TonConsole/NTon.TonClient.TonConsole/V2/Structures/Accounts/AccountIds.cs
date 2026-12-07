using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A list of account addresses.
/// </summary>
/// <remarks>Schema name: #/components/requestBodies/AccountIDs</remarks>
internal readonly struct AccountIds
{
    [JsonPropertyName("account_ids")]
    public IEnumerable<IAddress> List { get; init; }
}