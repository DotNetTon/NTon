using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.lookupBlockWithProof " +
    "mode:# " +
    "id:tonNode.blockId " +
    "mc_block_id:tonNode.blockIdExt " +
    "lt:mode.1?long " +
    "utime:mode.2?int " +
    "= liteServer.LookupBlockResult"
)]
public record LookupBlockWithProof : TLSchema<LookupBlockWithProof>, ILiteServerRequest<LookupBlockResult>
{
    public LookupBlockMode Mode { get; init; }
    public required TonNodeBlockId Id { get; init; }
    public required TonNodeBlockIdExt McBlockId { get; init; }
    public long? Lt { get; init; }
    public int? UTime { get; init; }

    /// <inheritdoc/>
    public LookupBlockWithProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public LookupBlockWithProof(ref TLReader reader)
    {
        Mode = (LookupBlockMode)reader.ReadUInt32();
        Id = new(ref reader);
        McBlockId = new(ref reader);

        if ((Mode & LookupBlockMode.ByLt) != 0)
            Lt = reader.ReadInt64();

        if ((Mode & LookupBlockMode.ByUTime) != 0)
            UTime = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            4 +
            Id.GetPayloadSize(false) +
            McBlockId.GetPayloadSize(false) +
            ((Mode & LookupBlockMode.ByLt) != 0 ? 8 : 0) +
            ((Mode & LookupBlockMode.ByUTime) != 0 ? 4 : 0);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.WriteSchema(Id, false);
        writer.WriteSchema(McBlockId, false);

        if ((Mode & LookupBlockMode.ByLt) != 0)
        {
            if (!Lt.HasValue)
                throw new TLWriterException($"Need to pass the parament {nameof(Lt)}.", ref writer);

            writer.Write(Lt.Value);
        }

        if ((Mode & LookupBlockMode.ByUTime) != 0)
        {
            if (!UTime.HasValue)
                throw new TLWriterException($"Need to pass the parament {nameof(UTime)}.", ref writer);

            writer.Write(UTime.Value);
        }
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new LookupBlockWithProof(ref reader);
}