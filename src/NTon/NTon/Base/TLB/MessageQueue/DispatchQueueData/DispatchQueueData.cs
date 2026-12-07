using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.MessageQueue;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(DispatchQueueDataV1), "dispatch_queue_aug_old")]
[JsonDerivedType(typeof(DispatchQueueDataV2), "dispatch_queue_aug")]
public abstract record DispatchQueueData : TLBSchema, IDeserializableTLBSchema<DispatchQueueData>
{
    [JsonPropertyName("min_created_lt")]
    public ulong MinCreatedLt { get; init; }

    /// <inheritdoc/>
    internal DispatchQueueData() { }

    /// <inheritdoc/>
    internal DispatchQueueData(ref CellSlice slice) : base(ref slice) { }
    public static DispatchQueueData Deserialize(ref CellSlice slice)
    {
        if (!slice.LoadBit())
            return new DispatchQueueDataV1(ref slice);

        if (!slice.LoadBit())
            return new DispatchQueueDataV2(ref slice);

        throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
            [
                0b0,
                0b10
            ],
            0b11,
            ref slice
        );
    }
}