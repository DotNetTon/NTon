using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt32 = NTon.Base.TLB.Integers.UInt32;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter represents the configuration of a workchain in the TON Blockchain.
/// Workchains in the TON Blockchain are designed as independent blockchains that can operate in parallel,
/// allowing TON to scale and process a very large number of transactions and smart contracts.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-12-workchain-config"/>
[TLBSchema("_ workchains:(HashmapE 32 WorkchainDescr) = ConfigParam 12")]
public class Workchains : HashMapE<TLBUInt32, WorkchainDescription>, IConfigParam, IDeserializableTLBSchema<Workchains>
{
    public static int Key => 12;

    /// <inheritdoc/>
    public Workchains() : base(TLBUInt32.BitsCount) { }

    /// <inheritdoc/>
    public Workchains(int capacity) : base(TLBUInt32.BitsCount, capacity) { }

    /// <inheritdoc/>
    public Workchains(ICollection<KeyValuePair<TLBUInt32, WorkchainDescription>> values)
        : base(values, TLBUInt32.BitsCount) { }

    /// <inheritdoc/>
    public Workchains(ref CellSlice slice) : base(ref slice, TLBUInt32.BitsCount) { }
    public new static Workchains Deserialize(ref CellSlice slice) => new(ref slice);
}