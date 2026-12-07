using NTon.TL;
using NTon.TL.Json;

namespace NTon.TonNode.Consensus.TL;

[JsonPolymorphicSchema<ICandidateParent>]
public interface ICandidateParent : IDeserializableTLSchema, IJsonPolymorphicSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == CandidateParent.OpCode)
            return new CandidateParent(ref reader);

        if (opCode == CandidateWithoutParents.OpCode)
            return CandidateWithoutParents.Instance;

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                CandidateParent.OpCode,
                CandidateWithoutParents.OpCode
            ],
            opCode,
            ref reader
        );
    }
    static Type IJsonPolymorphicSchema.ResolveType(string type)
    {
        if (type == CandidateParent.MetaData.Type)
            return typeof(CandidateParent);

        if (type == CandidateWithoutParents.MetaData.Type)
            return typeof(CandidateWithoutParents);

        throw new PolymorphicSchemaJsonException(
            [
                CandidateParent.MetaData.Type,
                CandidateWithoutParents.MetaData.Type
            ],
            type
        );
    }
}