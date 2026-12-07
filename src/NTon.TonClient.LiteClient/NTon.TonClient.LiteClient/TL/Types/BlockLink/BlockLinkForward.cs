using System.Diagnostics.CodeAnalysis;
using NTon.Proofs;
using NTon.TL;
using NTon.TLB.Cells;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.blockLinkForward " +
    "to_key_block:Bool " +
    "from:tonNode.blockIdExt " +
    "to:tonNode.blockIdExt " +
    "dest_proof:bytes " +
    "config_proof:bytes " +
    "signatures:liteServer.SignatureSet " +
    "= liteServer.BlockLink"
)]
public record BlockLinkForward : BlockLink<BlockLinkForward>, IDeserializableTLSchema
{
    public required MerkleShardStateProof ConfigProof { get; init; }
    public required ISignatureSet Signatures { get; init; }

    /// <inheritdoc/>
    public BlockLinkForward() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockLinkForward(ref TLReader reader) : base(ref reader)
    {
        ConfigProof = new(Cell.FromBoC(reader.ReadTLArray()));
        ConfigProof.Verify();
        Signatures = reader.ReadSchema<ISignatureSet>();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            //TLArray.GetSize(ConfigProof.Length) +
            Signatures.GetPayloadSize(true);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        //.AllocateBytes(ConfigProof);
        writer.WriteSchema(Signatures, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new BlockLinkForward(ref reader);
}