using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Stack;

namespace NTon.Dex.DeDust.TLB;

/// <summary>
/// A reserves of the assets in a pool.
/// </summary>
public readonly record struct PoolReserves : IDeserializableVmStackSchema<PoolReserves>
{
    /// <summary>
    /// Reserve of asset0.
    /// </summary>
    public Coins ReserveOfAsset0 { get; init; } = Coins.Zero;

    /// <summary>
    /// Reserve of asset1.
    /// </summary>
    public Coins ReserveOfAsset1 { get; init; } = Coins.Zero;

    /// <inheritdoc cref="VmStackSchema(ref VmStackReader)"/>
    public PoolReserves(ref VmStackReader reader)
    {
        ReserveOfAsset0 = reader.LoadCoins();
        ReserveOfAsset1 = reader.LoadCoins();
    }
    public void Serialize(ref VmStackWriter writer)
    {
        writer.StoreCoins(ReserveOfAsset0);
        writer.StoreCoins(ReserveOfAsset1);
    }
    public static PoolReserves Deserialize(ref VmStackReader reader) => new(ref reader);
}