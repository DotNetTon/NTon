using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

public abstract record BlockLink<TSelf> : TLSchema<TSelf>, IBlockLink, ILiteServerResponse
    where TSelf : BlockLink<TSelf>
{
    public bool ToKeyBlock { get; init; }
    public required TonNodeBlockIdExt From { get; init; }
    public required TonNodeBlockIdExt To { get; init; }
    public required MerkleBlockProof DestProof { get; init; }

    /// <inheritdoc/>
    public BlockLink() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockLink(ref TLReader reader)
    {
        ToKeyBlock = reader.ReadBool();
        From = new(ref reader);
        To = new(ref reader);

        ReadOnlySpan<byte> bytes = reader.ReadTLArray();

        if (bytes.Length > 0)
            DestProof = new(Cell.FromBoC(bytes));
        else
            throw new NotImplementedException(nameof(DestProof));
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            4 +
            From.GetPayloadSize(false) +
            To.GetPayloadSize(false)/* +
            TLArray.GetSize(DestProof.Length)*/;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(ToKeyBlock);
        writer.WriteSchema(From, false);
        writer.WriteSchema(To, false);
        /*.AllocateBytes(DestProof)*/;
    }
}