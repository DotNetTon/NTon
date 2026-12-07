using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("dispatch_queue_aug_old$0 min_created_lt:uint63 = DispatchQueueAugData")]
public record DispatchQueueDataV1 : DispatchQueueData
{
    /// <inheritdoc/>
    public DispatchQueueDataV1() { }

    /// <inheritdoc/>
    internal DispatchQueueDataV1(ref CellSlice slice) : base(ref slice)
        => MinCreatedLt = slice.LoadUInt64(63);
    public override int GetPayloadSize() => 64;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(false); // dispatch_queue_aug_old$0
        builder.StoreUInt64(MinCreatedLt, 63);
    }
}