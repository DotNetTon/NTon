using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("out_msg_queue_extra#0 dispatch_queue:DispatchQueue out_queue_size:(Maybe uint48) = OutMsgQueueExtra")]
public record OutMsgQueueExtra : TLBSchema, IDeserializableTLBSchema<OutMsgQueueExtra>
{
    internal const byte OpCode = 0x0;

    [JsonPropertyName("dispatch_queue")]
    public DispatchQueue DispatchQueue { get; init; } = DispatchQueue.Empty;

    [JsonPropertyName("out_queue_size")]
    public ulong? OutQueueSize { get; init; }

    private static readonly TLBDeserializer<ulong> LoadDelegate = (ref x) => x.LoadUInt64(48);
    private static readonly TLBSerializer<ulong> StoreDelegate = (ref x, value) => x.StoreUInt64(value, 48);

    /// <inheritdoc/>
    public OutMsgQueueExtra() { }

    /// <inheritdoc/>
    public OutMsgQueueExtra(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(4), ref slice);

        DispatchQueue = new(ref slice);
        OutQueueSize = slice.LoadMaybeValue(LoadDelegate);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreSchema(DispatchQueue);
        builder.StoreMaybeValue(OutQueueSize, StoreDelegate);
    }
    public static OutMsgQueueExtra Deserialize(ref CellSlice slice) => new(ref slice);
}