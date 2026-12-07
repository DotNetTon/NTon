using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

public readonly record struct TonApiOutMsgQueueSizes
{
    [JsonPropertyName("ext_msg_queue_size_limit")]
    public int ExtMsgQueueSizeLimit { get; init; }

    [JsonPropertyName("shards")]
    public IReadOnlyList<Shard> Shards { get; init; }
    public readonly record struct Shard
    {
        [JsonPropertyName("id")]
        public TonApiBlockIdExt Id { get; init; }

        [JsonPropertyName("size")]
        public int Size { get; init; }
    }
}