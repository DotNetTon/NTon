using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A stacking pool info.
/// </summary>
public readonly record struct StakingPool
{
    [JsonPropertyName("implementation")]
    public PoolImplementation Implementation { get; init; }

    [JsonPropertyName("pool")]
    public PoolInfo Pool { get; init; }
}