using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Config;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(GasPrices), "gas_prices")]
[JsonDerivedType(typeof(GasPricesExt), "gas_prices_ext")]
[JsonDerivedType(typeof(GasFlatPrefix), "gas_flat_pfx")]
public abstract record GasLimitsPrices : TLBSchema, IDeserializableTLBSchema<GasLimitsPrices>
{
    /// <inheritdoc/>
    internal GasLimitsPrices() { }

    /// <inheritdoc/>
    internal GasLimitsPrices(ref CellSlice slice) : base(ref slice) { }
    public static GasLimitsPrices Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            GasPrices.OpCode => new GasPrices(ref slice),
            GasPricesExt.OpCode => new GasPricesExt(ref slice),
            GasFlatPrefix.OpCode => new GasFlatPrefix(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    GasPrices.OpCode,
                    GasPricesExt.OpCode,
                    GasFlatPrefix.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}