using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.sessionId workchain:int shard:long cc_seqno:int opts_hash:int256 = tonNode.SessionId")]
public record SessionId : TLSchema<SessionId>, IDeserializableTLSchema
{
    [JsonPropertyName("workchain")]
    public int Workchain { get; init; }

    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    [JsonPropertyName("shard")]
    public long Shard { get; init; }

    [JsonPropertyName("cc_seqno")]
    public uint CatchainSeqNo { get; init; }

    [JsonPropertyName("opts_hash")]
    public Hash OptsHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public SessionId() { }

    /// <inheritdoc/>
    public SessionId(ref TLReader reader)
    {
        Workchain = reader.ReadInt32();
        Shard = reader.ReadInt64();
        CatchainSeqNo = reader.ReadUInt32();
        OptsHash = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + OptsHash.GetPayloadSize(false) + 16;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Workchain);
        writer.Write(Shard);
        writer.Write(CatchainSeqNo);
        writer.WriteSchema(OptsHash, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new SessionId(ref reader);
}