using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// Transactions of this type can be inserted by validators at their discretion.
/// They do not process any inbound messages and do not invoke any code.
/// Their only effect is to collect storage payments from an account, affecting its storage statistics and balance.
/// If the resulting Toncoin balance of the account drops below a certain amount,
/// the account may be frozen, and its code and data replaced by their combined hash.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/transaction-layout#storage"/>
[TLBSchema("trans_storage$0001 storage_ph:TrStoragePhase = TransactionDescr")]
public record StorageTransaction : TransactionDescription
{
    /// <inheritdoc cref="TrStoragePhase"/>
    [JsonPropertyName("storage_ph")]
    public required TrStoragePhase StoragePh { get; init; }

    /// <inheritdoc/>
    public StorageTransaction() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal StorageTransaction(ref CellSlice slice) : base(ref slice) => StoragePh = new(ref slice);
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(0b0001, 4); // trans_storage$0001
        builder.StoreSchema(StoragePh);
    }
}