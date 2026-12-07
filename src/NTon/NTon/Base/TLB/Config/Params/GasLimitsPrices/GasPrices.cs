using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("gas_prices#dd " +
    "gas_price:uint64 " +
    "gas_limit:uint64 " +
    "gas_credit:uint64 " +
    "block_gas_limit:uint64 " +
    "freeze_due_limit:uint64 " +
    "delete_due_limit:uint64 " +
    "= GasLimitsPrices"
)]
public record GasPrices : GasLimitsPrices
{
    internal const byte OpCode = 0xDD;

    /// <summary>
    /// The price of gas in the network, in nanotons per 65536 gas units.
    /// </summary>
    [JsonPropertyName("gas_price")]
    public ulong GasPrice { get; init; }

    /// <summary>
    /// The maximum amount of gas that can be consumed per transaction.
    /// </summary>
    [JsonPropertyName("gas_limit")]
    public ulong GasLimit { get; init; }

    /// <summary>
    /// A credit in gas units provided to transactions to process an external message.
    /// </summary>
    [JsonPropertyName("gas_credit")]
    public ulong GasCredit { get; init; }

    /// <summary>
    /// The maximum amount of gas that can be consumed within a single block.
    /// </summary>
    [JsonPropertyName("block_gas_limit")]
    public ulong BlockGasLimit { get; init; }

    /// <summary>
    /// The limit of accumulated storage fees (in nanotons) at which a contract is frozen, respectively.
    /// </summary>
    [JsonPropertyName("freeze_due_limit")]
    public ulong FreezeDueLimit { get; init; }

    /// <summary>
    /// The limit of accumulated storage fees (in nanotons) at which a contract is deleted, respectively.
    /// </summary>
    [JsonPropertyName("delete_due_limit")]
    public ulong DeleteDueLimit { get; init; }

    /// <inheritdoc/>
    public GasPrices() { }

    /// <inheritdoc/>
    internal GasPrices(ref CellSlice slice) : base(ref slice)
    {
        GasPrice = slice.LoadUInt64();
        GasLimit = slice.LoadUInt64();
        GasCredit = slice.LoadUInt64();
        BlockGasLimit = slice.LoadUInt64();
        FreezeDueLimit = slice.LoadUInt64();
        DeleteDueLimit = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 392;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt64(GasPrice);
        builder.StoreUInt64(GasLimit);
        builder.StoreUInt64(GasCredit);
        builder.StoreUInt64(BlockGasLimit);
        builder.StoreUInt64(FreezeDueLimit);
        builder.StoreUInt64(DeleteDueLimit);
    }
}