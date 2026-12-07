using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.TokenData;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(SnakeContent), "snake")]
[JsonDerivedType(typeof(ChunksContent), "chunks")]
public interface IContentData : IDeserializableTLBSchema<IContentData>
{
    static IContentData IDeserializableTLBSchema<IContentData>.Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            SnakeContent.OpCode => new SnakeContent(ref slice),
            ChunksContent.OpCode => new ChunksContent(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    SnakeContent.OpCode,
                    ChunksContent.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}