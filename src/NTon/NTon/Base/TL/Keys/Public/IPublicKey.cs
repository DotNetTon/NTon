using NTon.TL;
using NTon.TL.Json;

namespace NTon.Base.TL.Keys;

/// <summary>
/// Exposes an ADNL public key TL schema.
/// </summary>
[JsonPolymorphicSchema<IPublicKey>]
public interface IPublicKey : IDeserializableTLSchema, IJsonPolymorphicSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == PubAES.OpCode)
            return new PubAES(ref reader);

        if (opCode == PubED25519.OpCode)
            return new PubED25519(ref reader);

        if (opCode == PubOverlay.OpCode)
            return new PubOverlay(ref reader);

        if (opCode == PubUnenc.OpCode)
            return new PubUnenc(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                PubAES.OpCode,
                PubED25519.OpCode,
                PubOverlay.OpCode,
                PubUnenc.OpCode
            ],
            opCode,
            ref reader
        );
    }
    static Type IJsonPolymorphicSchema.ResolveType(string type)
    {
        if (type == PubAES.MetaData.Type)
            return typeof(PubAES);

        if (type == PubED25519.MetaData.Type)
            return typeof(PubED25519);

        if (type == PubOverlay.MetaData.Type)
            return typeof(PubOverlay);

        if (type == PubUnenc.MetaData.Type)
            return typeof(PubUnenc);

        throw new PolymorphicSchemaJsonException(
            [
                PubAES.MetaData.Type,
                PubED25519.MetaData.Type,
                PubOverlay.MetaData.Type,
                PubUnenc.MetaData.Type
            ],
            type
        );
    }
}