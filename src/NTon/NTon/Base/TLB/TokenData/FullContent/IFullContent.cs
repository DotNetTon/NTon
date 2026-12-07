using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.TokenData;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(OnChain), "onchain")]
[JsonDerivedType(typeof(OffChain), "offchain")]
public interface IFullContent : IDeserializableTLBSchema<IFullContent>
{
    static IFullContent IDeserializableTLBSchema<IFullContent>.Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            OnChain.OpCode => new OnChain(ref slice),
            OffChain.OpCode => new OffChain(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    OnChain.OpCode,
                    OffChain.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}