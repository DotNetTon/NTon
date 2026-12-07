using NTon.TL;
using NTon.TL.Json;

namespace NTon.TonNode.Consensus.TL;

[JsonPolymorphicSchema<IUnsignedVote>]
public interface IUnsignedVote : IDeserializableTLSchema, IJsonPolymorphicSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == NotarizeVote.OpCode)
            return new NotarizeVote(ref reader);

        if (opCode == FinalizeVote.OpCode)
            return new FinalizeVote(ref reader);

        if (opCode == SkipVote.OpCode)
            return new SkipVote(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                NotarizeVote.OpCode,
                FinalizeVote.OpCode,
                SkipVote.OpCode
            ],
            opCode,
            ref reader
        );
    }
    static Type IJsonPolymorphicSchema.ResolveType(string type)
    {
        if (type == NotarizeVote.MetaData.Type)
            return typeof(NotarizeVote);

        if (type == FinalizeVote.MetaData.Type)
            return typeof(FinalizeVote);

        if (type == SkipVote.MetaData.Type)
            return typeof(SkipVote);

        throw new PolymorphicSchemaJsonException(
            [
                NotarizeVote.MetaData.Type,
                FinalizeVote.MetaData.Type,
                SkipVote.MetaData.Type,
            ],
            type
        );
    }
}