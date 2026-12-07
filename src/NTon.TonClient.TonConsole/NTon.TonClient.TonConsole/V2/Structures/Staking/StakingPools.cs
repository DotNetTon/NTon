using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct StakingPools
{
    [JsonPropertyName("pools")]
    public IReadOnlyList<PoolInfo> Pools { get; init; }

    [JsonPropertyName("implementations")]
    public IReadOnlyDictionary<PoolImplementationType, PoolImplementation> Implementations { get; init; }
}