using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("imported_msg_queue_limits#d3 max_bytes:# max_msgs:# = ImportedMsgQueueLimits")]
public record ImportedMsgQueueLimits : TLBSchema, IDeserializableTLBSchema<ImportedMsgQueueLimits>
{
    internal const byte OpCode = 0xD3;

    [JsonPropertyName("max_bytes")]
    public uint MaxBytes { get; init; }

    [JsonPropertyName("max_msgs")]
    public uint MaxMessages { get; init; }

    /// <inheritdoc/>
    public ImportedMsgQueueLimits() { }

    /// <inheritdoc/>
    public ImportedMsgQueueLimits(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        MaxBytes = slice.LoadUInt32();
        MaxMessages = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 72;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt32(MaxBytes);
        builder.StoreUInt32(MaxMessages);
    }
    public static ImportedMsgQueueLimits Deserialize(ref CellSlice slice) => new(ref slice);
}