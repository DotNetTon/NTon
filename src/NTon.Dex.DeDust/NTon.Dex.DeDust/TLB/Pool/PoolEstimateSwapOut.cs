using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Stack;

namespace NTon.Dex.DeDust.TLB;

/// <summary>
/// An expected output from a given input.
/// </summary>
public readonly record struct PoolEstimateSwapOut : IDeserializableVmStackSchema<PoolEstimateSwapOut>
{
    /// <summary>
    /// The output asset of a swap.
    /// </summary>
    public required Asset AssetOut { get; init; }

    /// <summary>
    /// The amount of <see cref="AssetOut"/>.
    /// </summary>
    public Coins AmountOut { get; init; } = Coins.Zero;

    /// <summary>
    /// The amount of asset_in asset given as a fee.
    /// </summary>
    public Coins TradeFee { get; init; } = Coins.Zero;

    /// <inheritdoc cref="VmStackSchema(ref VmStackReader)"/>
    [SetsRequiredMembers]
    public PoolEstimateSwapOut(ref VmStackReader reader)
    {
        AssetOut = reader.LoadTLBSchema<Asset>();
        AmountOut = reader.LoadCoins();
        TradeFee = reader.LoadCoins();
    }
    public void Serialize(ref VmStackWriter writer)
    {
        writer.StoreCellSlice(AssetOut);
        writer.StoreCoins(AmountOut);
        writer.StoreCoins(TradeFee);
    }
    public static PoolEstimateSwapOut Deserialize(ref VmStackReader reader) => new(ref reader);
}