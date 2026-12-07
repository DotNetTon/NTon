using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("gas_prices_ext#de " +
    "gas_price:uint64 " +
    "gas_limit:uint64 " +
    "special_gas_limit:uint64 " +
    "gas_credit:uint64 " +
    "block_gas_limit:uint64 " +
    "freeze_due_limit:uint64 " +
    "delete_due_limit:uint64 " +
    "= GasLimitsPrices"
)]
public record GasPricesExt : GasLimitsPrices
{
    internal const byte OpCode = 0xDE;

    /// <inheritdoc cref="GasPrices.GasPrice"/>
    [JsonPropertyName("gas_price")]
    public ulong GasPrice { get; init; }

    /// <inheritdoc cref="GasPrices.GasLimit"/>
    [JsonPropertyName("gas_limit")]
    public ulong GasLimit { get; init; }

    /// <summary>
    /// The limit on the amount of gas that can be consumed per transaction of a special (system) contract.
    /// </summary>
    [JsonPropertyName("special_gas_limit")]
    public ulong SpecialGasLimit { get; init; }

    /// <inheritdoc cref="GasPrices.GasCredit"/>
    [JsonPropertyName("gas_credit")]
    public ulong GasCredit { get; init; }

    /// <inheritdoc cref="GasPrices.BlockGasLimit"/>
    [JsonPropertyName("block_gas_limit")]
    public ulong BlockGasLimit { get; init; }

    /// <inheritdoc cref="GasPrices.FreezeDueLimit"/>
    [JsonPropertyName("freeze_due_limit")]
    public ulong FreezeDueLimit { get; init; }

    /// <inheritdoc cref="GasPrices.DeleteDueLimit"/>
    [JsonPropertyName("delete_due_limit")]
    public ulong DeleteDueLimit { get; init; }

    /// <inheritdoc/>
    public GasPricesExt() { }

    /// <inheritdoc/>
    internal GasPricesExt(ref CellSlice slice) : base(ref slice)
    {
        GasPrice = slice.LoadUInt64();
        GasLimit = slice.LoadUInt64();
        SpecialGasLimit = slice.LoadUInt64();
        GasCredit = slice.LoadUInt64();
        BlockGasLimit = slice.LoadUInt64();
        FreezeDueLimit = slice.LoadUInt64();
        DeleteDueLimit = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 456;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt64(GasPrice);
        builder.StoreUInt64(GasLimit);
        builder.StoreUInt64(SpecialGasLimit);
        builder.StoreUInt64(GasCredit);
        builder.StoreUInt64(BlockGasLimit);
        builder.StoreUInt64(FreezeDueLimit);
        builder.StoreUInt64(DeleteDueLimit);
    }
}