using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Storage;

[TLBSchema("storage_info$_ " +
    "used:StorageUsed " +
    "storage_extra:StorageExtraInfo " +
    "last_paid:uint32 " +
    "due_payment:(Maybe Grams) " +
    "= StorageInfo"
)]
public record StorageInfo : TLBSchema, IDeserializableTLBSchema<StorageInfo>
{
    [JsonPropertyName("used")]
    public required StorageUsed Used { get; init; }

    [JsonPropertyName("storage_extra")]
    public required StorageExtra StorageExtra { get; init; }

    /// <summary>
    /// The time of the last payment.
    /// </summary>
    [JsonPropertyName("last_paid")]
    public uint LastPaid { get; init; }

    [JsonPropertyName("due_payment")]
    public Grams? DuePayment { get; init; }

    /// <inheritdoc/>
    public StorageInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public StorageInfo(ref CellSlice slice) : base(ref slice)
    {
        Used = new(ref slice);
        StorageExtra = slice.Load<StorageExtra>();
        LastPaid = slice.LoadUInt32();
        DuePayment = slice.LoadMaybe<Grams>();
    }
    public override int GetPayloadSize() => 33 + Used.GetPayloadSize() + (DuePayment?.GetPayloadSize() ?? 0);
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreSchema(Used);
        builder.StoreSchema(StorageExtra);
        builder.StoreUInt32(LastPaid);
        builder.StoreMaybe(DuePayment);
    }
    public static StorageInfo Deserialize(ref CellSlice slice) => new(ref slice);
}