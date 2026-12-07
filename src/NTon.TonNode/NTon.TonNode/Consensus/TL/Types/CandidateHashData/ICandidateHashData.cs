using System.Text.Json.Serialization;
using NTon.TL;
using NTon.TL.Json;
using NTon.TonNode.TL;

namespace NTon.TonNode.Consensus.TL;

[JsonPolymorphicSchema<ICandidateHashData>]
public interface ICandidateHashData : IDeserializableTLSchema, IJsonPolymorphicSchema
{
    static bool ITLSchema.IsBoxed => true;

    [JsonPropertyName("block")]
    TonNodeBlockIdExt Block { get; }
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == CandidateHashDataOrdinary.OpCode)
            return new CandidateHashDataOrdinary(ref reader);

        if (opCode == CandidateHashDataEmpty.OpCode)
            return new CandidateHashDataEmpty(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                CandidateHashDataOrdinary.OpCode,
                CandidateHashDataEmpty.OpCode
            ],
            opCode,
            ref reader
        );
    }
    static Type IJsonPolymorphicSchema.ResolveType(string type)
    {
        if (type == CandidateHashDataOrdinary.MetaData.Type)
            return typeof(CandidateHashDataOrdinary);

        if (type == CandidateHashDataEmpty.MetaData.Type)
            return typeof(CandidateHashDataEmpty);

        throw new PolymorphicSchemaJsonException(
            [
                CandidateHashDataOrdinary.MetaData.Type,
                CandidateHashDataEmpty.MetaData.Type
            ],
            type
        );
    }
}