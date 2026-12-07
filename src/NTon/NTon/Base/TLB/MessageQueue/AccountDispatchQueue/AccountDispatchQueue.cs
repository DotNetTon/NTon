using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.MessageQueue;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(AccountDispatchQueueV1), "account_dispatch_queue_old")]
[JsonDerivedType(typeof(AccountDispatchQueueV1), "account_dispatch_queue")]
public abstract record AccountDispatchQueue : TLBSchema, IDeserializableTLBSchema<AccountDispatchQueue>
{
    [JsonPropertyName("messages")]
    public required EnqueuedMessages Messages { get; init; }

    [JsonPropertyName("count")]
    public ulong Count { get; init; }

    /// <inheritdoc/>
    internal AccountDispatchQueue() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal AccountDispatchQueue(ref CellSlice slice) : base(ref slice)
    {
        Messages = slice.LoadRef<EnqueuedMessages>();
        Count = slice.LoadUInt64(48);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreRefSchema(Messages);
        builder.StoreUInt64(Count, 48);
    }
    public static AccountDispatchQueue Deserialize(ref CellSlice slice)
    {
        if (slice.LoadBit())
            return new AccountDispatchQueueV1(ref slice);

        slice.SkipBits(2);

        return new AccountDispatchQueueV2(ref slice);
    }
}