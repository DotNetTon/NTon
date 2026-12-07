using System.Diagnostics.CodeAnalysis;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.getBlockProof " +
    "mode:# " +
    "known_block:tonNode.blockIdExt " +
    "target_block:mode.0?tonNode.blockIdExt " +
    "= liteServer.PartialBlockProof"
)]
public record GetBlockProof : TLSchema<GetBlockProof>, ILiteServerRequest<PartialBlockProof>
{
    public BlockProofMode Mode { get; init; }
    public required TonNodeBlockIdExt KnownBlock { get; init; }
    public TonNodeBlockIdExt? TargetBlock { get; init; }

    /// <inheritdoc/>
    public GetBlockProof() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetBlockProof(ref TLReader reader)
    {
        Mode = (BlockProofMode)reader.ReadUInt32();
        KnownBlock = new(ref reader);

        if ((Mode & BlockProofMode.TargetBlock) != 0)
            TargetBlock = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            4 +
            KnownBlock.GetPayloadSize(false) +
            ((Mode & BlockProofMode.TargetBlock) != 0 ? ITLSchema.GetPayloadSize(TargetBlock, false) : 0);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.WriteSchema(KnownBlock, false);

        if ((Mode & BlockProofMode.TargetBlock) != 0)
        {
            if (TargetBlock == null)
                throw new TLWriterException($"Need to pass the parament {nameof(TargetBlock)}.", ref writer);

            TargetBlock.Serialize(ref writer, false);
        }
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetBlockProof(ref reader);
}