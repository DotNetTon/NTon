using NTon.Base.TLB.Currency;
using NTon.Base.TLB.HashMaps;
using NTon.Base.TLB.Transactions;
using NTon.TLB;
using TLBUInt64 = NTon.Base.TLB.Integers.UInt64;

namespace NTon.Base.TLB.Blocks;

/// <summary>
/// Key - <see cref="Transaction.Lt"/>
/// </summary>
[TLBSchema("_ (HashmapAug 64 ^Transaction CurrencyCollection) = AccountBlockTransactions")] // not real schema
public class AccountBlockTransactions :
    HashMapAug<TLBUInt64, Ref<Transaction>, CurrencyCollection>,
    IDeserializableTLBSchema<AccountBlockTransactions>
{
    /// <summary>
    /// Represents an empty instance of the <see cref="AccountBlockTransactions"/> class.
    /// </summary>
    public static AccountBlockTransactions Empty { get; } = new();

    /// <inheritdoc/>
    public AccountBlockTransactions() : base(TLBUInt64.BitsCount) { }

    /// <inheritdoc/>
    public AccountBlockTransactions(int capacity) : base(TLBUInt64.BitsCount, capacity) { }

    /// <inheritdoc/>
    public AccountBlockTransactions(ICollection<KeyValuePair<TLBUInt64, Ref<Transaction>>> values)
        : base(values, TLBUInt64.BitsCount) { }

    /// <inheritdoc/>
    public AccountBlockTransactions(ref CellSlice slice) : base(ref slice, TLBUInt64.BitsCount) { }
    public new static AccountBlockTransactions Deserialize(ref CellSlice slice) => new(ref slice);
}