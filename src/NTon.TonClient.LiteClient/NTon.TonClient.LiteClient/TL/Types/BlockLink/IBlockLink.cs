using NTon.Proofs;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

public interface IBlockLink : IDeserializableTLSchema
{
    static bool ITLSchema.IsBoxed => true;
    bool ToKeyBlock { get; init; }
    TonNodeBlockIdExt From { get; init; }
    TonNodeBlockIdExt To { get; init; }
    MerkleBlockProof DestProof { get; init; }
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == BlockLinkBack.OpCode)
            return new BlockLinkBack(ref reader);

        if (opCode == BlockLinkForward.OpCode)
            return new BlockLinkForward(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                BlockLinkBack.OpCode,
                BlockLinkForward.OpCode
            ],
            opCode,
            ref reader
        );
    }
}