using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("dispatch_queue_aug$10 min_created_lt:uint64 total_balance:CurrencyCollection = DispatchQueueAugData")]
public record DispatchQueueDataV2 : DispatchQueueData
{
    [JsonPropertyName("total_balance")]
    public required CurrencyCollection TotalBalance { get; init; }

    /// <inheritdoc/>
    public DispatchQueueDataV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal DispatchQueueDataV2(ref CellSlice slice) : base(ref slice)
    {
        MinCreatedLt = slice.LoadUInt64();
        TotalBalance = new(ref slice);
    }
    public override int GetPayloadSize() => 66 + TotalBalance.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(0b10, 2); // dispatch_queue_aug$10
        builder.StoreUInt64(MinCreatedLt);
        builder.StoreSchema(TotalBalance);
    }
}