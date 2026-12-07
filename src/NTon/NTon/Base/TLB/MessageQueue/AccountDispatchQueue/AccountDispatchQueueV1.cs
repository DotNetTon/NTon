using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("account_dispatch_queue_old$1 " +
    "messages:^(Hashmap 64 EnqueuedMsg) " +
    "count:uint48 " +
    "= AccountDispatchQueue"
)]
public record AccountDispatchQueueV1 : AccountDispatchQueue
{
    /// <inheritdoc/>
    public AccountDispatchQueueV1() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public AccountDispatchQueueV1(ref CellSlice slice) : base(ref slice) { }
    public override int GetPayloadSize() => 49;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(true); // account_dispatch_queue_old$1
        base.Serialize(ref builder);
    }
}