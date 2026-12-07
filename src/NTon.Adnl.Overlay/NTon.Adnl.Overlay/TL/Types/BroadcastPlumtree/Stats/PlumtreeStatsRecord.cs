using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.Overlay.TL;

[TLSchema("overlay.plumtreeStatsRecord " +
    "src:int256 " +
    "epoch:int " +
    "tree_index:int " +
    "eager_0:(vector long) " +
    "eager_index:(vector long) " +
    "delivered_bcsts:int " +
    "parts_in_p99_bcsts:int " +
    "useful_avg_ms:int " +
    "useful_max_ms:int " +
    "useful_p99_ms:int " +
    "= overlay.PlumtreeStatsRecord"
)]
public record PlumtreeStatsRecord : TLSchema<PlumtreeStatsRecord>, IDeserializableTLSchema
{
    [JsonPropertyName("src")]
    public Hash Source { get; init; } = Hash.Zero;

    [JsonPropertyName("epoch")]
    public int Epoch { get; init; }

    [JsonPropertyName("tree_index")]
    public int TreeIndex { get; init; }

    [JsonPropertyName("eager_0")]
    public required IReadOnlyList<long> Eager0 { get; init; }

    [JsonPropertyName("eager_index")]
    public required IReadOnlyList<long> EagerIndex { get; init; }

    [JsonPropertyName("delivered_bcsts")]
    public int DeliveredBroadcasts { get; init; }

    [JsonPropertyName("parts_in_p99_bcsts")]
    public int PartsInP99Broadcasts { get; init; }

    [JsonPropertyName("useful_avg_ms")]
    public int UsefulAvgMs { get; init; }

    [JsonPropertyName("useful_max_ms")]
    public int UsefulMaxMs { get; init; }

    [JsonPropertyName("useful_p99_ms")]
    public int UsefulP99Ms { get; init; }

    /// <inheritdoc/>
    public PlumtreeStatsRecord() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public PlumtreeStatsRecord(ref TLReader reader)
    {
        Source = new(ref reader);
        Epoch = reader.ReadInt32();
        TreeIndex = reader.ReadInt32();
        //Eager0 = reader.ReadSchemas<long>();
        //EagerIndex = reader.ReadSchemas<long>();
        DeliveredBroadcasts = reader.ReadInt32();
        PartsInP99Broadcasts = reader.ReadInt32();
        UsefulAvgMs = reader.ReadInt32();
        UsefulMaxMs = reader.ReadInt32();
        UsefulP99Ms = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Source.GetPayloadSize(false) +
            //Eager0 +
            //EagerIndex +
            28;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Source, false);
        writer.Write(Epoch);
        writer.Write(TreeIndex);
        //writer.WriteSchemas(Eager0);
        //writer.WriteSchemas(EagerIndex);
        writer.Write(DeliveredBroadcasts);
        writer.Write(PartsInP99Broadcasts);
        writer.Write(UsefulAvgMs);
        writer.Write(UsefulMaxMs);
        writer.Write(UsefulP99Ms);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new PlumtreeStatsRecord(ref reader);
}