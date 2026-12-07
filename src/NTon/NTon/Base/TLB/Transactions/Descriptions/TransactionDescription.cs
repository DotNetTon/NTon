using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// Represents a transaction description.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/transaction-layout#transactiondescr-types"/>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(OrdinaryTransaction), "trans_ord")]
[JsonDerivedType(typeof(StorageTransaction), "trans_storage")]
[JsonDerivedType(typeof(TickTockTransaction), "trans_tick_tock")]
[JsonDerivedType(typeof(SplitPrepareTransaction), "trans_split_prepare")]
[JsonDerivedType(typeof(SplitInstallTransaction), "trans_split_install")]
[JsonDerivedType(typeof(MergePrepareTransaction), "trans_merge_prepare")]
[JsonDerivedType(typeof(MergeInstallTransaction), "trans_merge_install")]
public abstract record TransactionDescription : TLBSchema, IDeserializableTLBSchema<TransactionDescription>
{
    /// <inheritdoc/>
    internal TransactionDescription() { }

    /// <inheritdoc/>
    internal TransactionDescription(ref CellSlice slice) : base(ref slice) { }
    public static TransactionDescription Deserialize(ref CellSlice slice)
    {
        if (!slice.LoadBit())
        {
            if (slice.LoadBit())
            {
                if (!slice.LoadBit())
                {
                    return !slice.LoadBit()
                        ? new SplitPrepareTransaction(ref slice)
                        : new SplitInstallTransaction(ref slice);
                }

                return !slice.LoadBit()
                    ? new MergePrepareTransaction(ref slice)
                    : new MergeInstallTransaction(ref slice);
            }

            if (!slice.LoadBit())
            {
                return !slice.LoadBit()
                    ? new OrdinaryTransaction(ref slice)
                    : new StorageTransaction(ref slice);
            }

            return new TickTockTransaction(ref slice);
        }

        throw new CellSliceException("Unknow transaction type.", ref slice);
    }
}