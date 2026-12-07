using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("gas_flat_pfx#d1 " +
    "flat_gas_limit:uint64 " +
    "flat_gas_price:uint64 " +
    "other:GasLimitsPrices " +
    "= GasLimitsPrices"
)]
public record GasFlatPrefix : GasLimitsPrices
{
    internal const byte OpCode = 0xD1;

    /// <summary>
    /// A certain starting amount of gas is provided at a price of flat_gas_price (to offset the costs of launching the TON Virtual Machine).
    /// </summary>
    [JsonPropertyName("flat_gas_limit")]
    public ulong FlatGasLimit { get; init; }

    /// <inheritdoc cref="FlatGasLimit"/>
    [JsonPropertyName("flat_gas_price")]
    public ulong FlatGasPrice { get; init; }

    [JsonPropertyName("other")]
    public required GasLimitsPrices Other { get; init; }

    /// <inheritdoc/>
    public GasFlatPrefix() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal GasFlatPrefix(ref CellSlice slice) : base(ref slice)
    {
        FlatGasLimit = slice.LoadUInt64();
        FlatGasPrice = slice.LoadUInt64();
        Other = slice.Load<GasLimitsPrices>();
    }
    public override int GetPayloadSize() => 136 + Other.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt64(FlatGasLimit);
        builder.StoreUInt64(FlatGasPrice);
        builder.StoreSchema(Other);
    }
}