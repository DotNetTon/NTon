using System.Text.Json.Serialization;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonCenter.V2;

internal readonly struct Shards
{
    [JsonPropertyName("shards")]
    public IReadOnlyList<TonNodeBlockIdExt> Ids { get; init; }
}