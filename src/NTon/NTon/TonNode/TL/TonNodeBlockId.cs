using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

/// <summary>
/// Represents a TON block identifier.
/// </summary>
[TLSchema("tonNode.blockId workchain:int shard:long seqno:int = tonNode.BlockId")]
public record TonNodeBlockId : TLSchema<TonNodeBlockId>, IDeserializableTLSchema, IBlockId
{
    [JsonPropertyName("workchain")]
    public Workchain Workchain { get; init; }

    [JsonPropertyName("shard")]
    public long Shard { get; init; }

    [JsonPropertyName("seqno")]
    public uint SeqNo { get; init; }

    /// <inheritdoc/>
    public TonNodeBlockId() { }

    /// <summary>
    /// Initializes a new instance of a TL schema from <see cref="IBlockId"/>.
    /// </summary>
    /// <param name="blockId">The block ID.</param>
    public TonNodeBlockId(IBlockId blockId)
    {
        Workchain = blockId.Workchain;
        Shard = blockId.Shard;
        SeqNo = blockId.SeqNo;
    }

    /// <inheritdoc/>
    public TonNodeBlockId(ref TLReader reader)
    {
        Workchain = (Workchain)reader.ReadInt32();
        Shard = reader.ReadInt64();
        SeqNo = reader.ReadUInt32();
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 16;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((int)Workchain);
        writer.Write(Shard);
        writer.Write(SeqNo);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TonNodeBlockId(ref reader);
}