using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("account_dispatch_queue$000 " +
    "messages:^(Hashmap 64 EnqueuedMsg) " +
    "count:uint48 " +
    "total_balance:CurrencyCollection " +
    "= AccountDispatchQueue"
)]
public record AccountDispatchQueueV2 : AccountDispatchQueue
{
    [JsonPropertyName("total_balance")]
    public CurrencyCollection TotalBalance { get; init; } = CurrencyCollection.Zero;

    /// <inheritdoc/>
    public AccountDispatchQueueV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public AccountDispatchQueueV2(ref CellSlice slice) : base(ref slice)
        => TotalBalance = new(ref slice);
    public override int GetPayloadSize() => 51 + TotalBalance.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBits(false, 3); // account_dispatch_queue$000
        base.Serialize(ref builder);
        builder.StoreSchema(TotalBalance);
    }
}