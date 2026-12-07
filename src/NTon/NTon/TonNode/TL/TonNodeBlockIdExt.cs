using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

/// <summary>
/// Represents an extended TON block identifier.
/// </summary>
[TLSchema("tonNode.blockIdExt " +
    "workchain:int " +
    "shard:long " +
    "seqno:int " +
    "root_hash:int256 " +
    "file_hash:int256 " +
    "= tonNode.BlockIdExt"
)]
public record TonNodeBlockIdExt : TLSchema<TonNodeBlockIdExt>, IDeserializableTLSchema, IBlockIdExt
{
    [JsonPropertyName("workchain")]
    public Workchain Workchain { get; init; }

    [JsonPropertyName("shard")]
    public long Shard { get; init; }

    [JsonPropertyName("seqno")]
    public uint SeqNo { get; init; }

    [JsonPropertyName("root_hash")]
    public Hash RootHash { get; init; } = Hash.Zero;

    [JsonPropertyName("file_hash")]
    public Hash FileHash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public TonNodeBlockIdExt() { }

    /// <summary>
    /// Initializes a new instance of a TL schema from <see cref="IBlockIdExt"/>.
    /// </summary>
    /// <param name="blockIdExt">The extended block ID.</param>
    public TonNodeBlockIdExt(IBlockIdExt blockIdExt)
    {
        Workchain = blockIdExt.Workchain;
        Shard = blockIdExt.Shard;
        SeqNo = blockIdExt.SeqNo;
        RootHash = blockIdExt.RootHash;
        FileHash = blockIdExt.FileHash;
    }

    /// <inheritdoc/>
    public TonNodeBlockIdExt(ref TLReader reader)
    {
        Workchain = (Workchain)reader.ReadInt32();
        Shard = reader.ReadInt64();
        SeqNo = reader.ReadUInt32();
        RootHash = new(ref reader);
        FileHash = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 80;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((int)Workchain);
        writer.Write(Shard);
        writer.Write(SeqNo);
        writer.WriteSchema(RootHash, false);
        writer.WriteSchema(FileHash, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new TonNodeBlockIdExt(ref reader);
    public static implicit operator TonNodeBlockId(TonNodeBlockIdExt value) => new(value);
}