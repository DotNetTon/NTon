using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.blockOutMsgQueueSize " +
    "mode:# " +
    "id:tonNode.blockIdExt " +
    "size:long " +
    "proof:mode.0?bytes " +
    "= liteServer.BlockOutMsgQueueSize"
)]
public record BlockOutMsgQueueSize : TLSchema<BlockOutMsgQueueSize>, ILiteServerResponse
{
    /// <summary>
    /// The request mode.
    /// </summary>
    public BlockOutMsgQueueSizeMode Mode { get; init; }

    /// <summary>
    /// The requested block.
    /// </summary>
    public required TonNodeBlockIdExt Id { get; init; }
    public long Size { get; init; }
    public MerkleBlockProof? Proof { get; init; }

    /// <inheritdoc/>
    public BlockOutMsgQueueSize() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockOutMsgQueueSize(ref TLReader reader)
    {
        Mode = (BlockOutMsgQueueSizeMode)reader.ReadUInt32();
        Id = new(ref reader);
        Size = reader.ReadInt64();

        if ((Mode & BlockOutMsgQueueSizeMode.WantProof) != 0)
        {
            Proof = new(Cell.FromBoC(reader.ReadTLArray()));
            Proof.Verify(Id.RootHash);
        }
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        throw new NotImplementedException();
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        throw new NotImplementedException();
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BlockOutMsgQueueSize(ref reader);
}