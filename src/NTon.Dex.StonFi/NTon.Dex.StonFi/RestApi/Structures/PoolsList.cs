using System.Text.Json.Serialization;

namespace NTon.Dex.StonFi.RestApi;

internal readonly struct PoolsList
{
    [JsonPropertyName("pool_list")]
    public IReadOnlyList<StonFiPoolInfo> List { get; init; }
}