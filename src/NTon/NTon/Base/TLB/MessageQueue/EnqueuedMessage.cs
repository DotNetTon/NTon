using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("_ enqueued_lt:uint64 out_msg:^MsgEnvelope = EnqueuedMsg")]
public record EnqueuedMessage : TLBSchema, IDeserializableTLBSchema<EnqueuedMessage>
{
    [JsonPropertyName("enqueued_lt")]
    public ulong EnqueuedLt { get; init; }

    [JsonPropertyName("out_msg")]
    public required MsgEnvelope OutMsg { get; init; }

    /// <inheritdoc/>
    public EnqueuedMessage() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public EnqueuedMessage(ref CellSlice slice) : base(ref slice)
    {
        EnqueuedLt = slice.LoadUInt64();
        OutMsg = slice.LoadRef<MsgEnvelope>();
    }
    public override int GetPayloadSize() => 64;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt64(EnqueuedLt);
        builder.StoreRefSchema(OutMsg);
    }
    public static EnqueuedMessage Deserialize(ref CellSlice slice) => new(ref slice);
}