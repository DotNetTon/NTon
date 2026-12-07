using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Crypto;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(CryptoSignatureSimple), "ed25519_signature")]
[JsonDerivedType(typeof(CryptoSignatureChained), "chained_signature")]
public interface ICryptoSignature : IDeserializableTLBSchema<ICryptoSignature>
{
    static ICryptoSignature IDeserializableTLBSchema<ICryptoSignature>.Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8(4);

        return opCode switch
        {
            CryptoSignatureSimple.OpCode => new CryptoSignatureSimple(ref slice),
            CryptoSignatureChained.OpCode => new CryptoSignatureChained(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    CryptoSignatureSimple.OpCode,
                    CryptoSignatureChained.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}