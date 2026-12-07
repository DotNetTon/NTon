using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Config;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(FormatExtended), "wfmt_ext")]
[JsonDerivedType(typeof(FormatBasic), "wfmt_basic")]
public abstract record WorkchainFormat : TLBSchema, IDeserializableTLBSchema<WorkchainFormat>
{
    /// <inheritdoc/>
    internal WorkchainFormat() { }

    /// <inheritdoc/>
    internal WorkchainFormat(ref CellSlice slice) : base(ref slice) { }
    public static WorkchainFormat Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8(4);

        return opCode switch
        {
            FormatExtended.OpCode => new FormatExtended(ref slice),
            FormatBasic.OpCode => new FormatBasic(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    FormatExtended.OpCode,
                    FormatBasic.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}