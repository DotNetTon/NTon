using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A pool history.
/// </summary>
internal readonly struct StakingPoolHistory
{
    [JsonPropertyName("apy")]
    public IReadOnlyList<ApyHistory> List { get; init; }
}