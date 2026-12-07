using NTon.TL;
using NTon.TL.Json;

namespace NTon.Base.TL.Keys;

/// <summary>
/// Exposes an ADNL private key TL schema.
/// </summary>
[JsonPolymorphicSchema<IPrivateKey>]
public interface IPrivateKey : IDeserializableTLSchema, IJsonPolymorphicSchema
{
    static bool ITLSchema.IsBoxed => true;
    static IDeserializableTLSchema IDeserializableTLSchema.Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (opCode == PkAES.OpCode)
            return new PkAES(ref reader);

        if (opCode == PkED25519.OpCode)
            return new PkED25519(ref reader);

        if (opCode == PkOverlay.OpCode)
            return new PkOverlay(ref reader);

        if (opCode == PkUnenc.OpCode)
            return new PkUnenc(ref reader);

        throw TLSchemaExtensions.OpCodeInvalidException(
            [
                PkAES.OpCode,
                PkED25519.OpCode,
                PkOverlay.OpCode,
                PkUnenc.OpCode
            ],
            opCode,
            ref reader
        );
    }
    static Type IJsonPolymorphicSchema.ResolveType(string type)
    {
        if (type == PkAES.MetaData.Type)
            return typeof(PkAES);

        if (type == PkED25519.MetaData.Type)
            return typeof(PkED25519);

        if (type == PkOverlay.MetaData.Type)
            return typeof(PkOverlay);

        if (type == PkUnenc.MetaData.Type)
            return typeof(PkUnenc);

        throw new PolymorphicSchemaJsonException(
            [
                PkAES.MetaData.Type,
                PkED25519.MetaData.Type,
                PkOverlay.MetaData.Type,
                PkUnenc.MetaData.Type
            ],
            type
        );
    }
}