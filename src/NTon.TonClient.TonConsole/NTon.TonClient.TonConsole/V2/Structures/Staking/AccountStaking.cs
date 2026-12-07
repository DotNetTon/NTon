using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// An account's pools.
/// </summary>
/// <remarks>Schema name: #/components/schemas/AccountStaking</remarks>
internal readonly struct AccountStaking
{
    [JsonPropertyName("pools")]
    public IReadOnlyList<AccountStakingInfo> List { get; init; }
}