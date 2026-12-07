using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt32 = NTon.Base.TLB.Integers.UInt32;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter represents the configuration for determining the prices for data storage on the TON Blockchain.
/// This serves as a measure to prevent spam and encourages network maintenance.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-18-storage-prices"/>
[TLBSchema("_ (Hashmap 32 StoragePrices) = ConfigParam 18")]
public class ConfigStoragePrices :
    HashMap<TLBUInt32, StoragePrices>,
    IConfigParam,
    IDeserializableTLBSchema<ConfigStoragePrices>
{
    public static int Key => 18;

    /// <inheritdoc/>
    public ConfigStoragePrices() : base(TLBUInt32.BitsCount) { }

    /// <inheritdoc/>
    public ConfigStoragePrices(int capacity) : base(TLBUInt32.BitsCount, capacity) { }

    /// <inheritdoc/>
    public ConfigStoragePrices(ICollection<KeyValuePair<TLBUInt32, StoragePrices>> values)
        : base(values, TLBUInt32.BitsCount) { }

    /// <inheritdoc/>
    public ConfigStoragePrices(ref CellSlice slice) : base(ref slice, TLBUInt32.BitsCount) { }
    public new static ConfigStoragePrices Deserialize(ref CellSlice slice) => new(ref slice);
}