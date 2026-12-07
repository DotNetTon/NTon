using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_import_deferred_tr$00101 in_msg:^MsgEnvelope out_msg:^MsgEnvelope = InMsg")]
public record MsgImportDeferredTr : InMsg
{
    internal const byte OpCode = 0b00101;

    [JsonPropertyName("in_msg")]
    public required MsgEnvelope InMessage { get; init; }

    [JsonPropertyName("out_msg")]
    public required MsgEnvelope OutMessage { get; init; }

    /// <inheritdoc/>
    public MsgImportDeferredTr() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgImportDeferredTr(ref CellSlice slice) : base(ref slice)
    {
        InMessage = slice.LoadRef<MsgEnvelope>();
        OutMessage = slice.LoadRef<MsgEnvelope>();
    }
    public override int GetPayloadSize() => 5;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 5); // msg_import_deferred_tr$00101
        builder.StoreRefSchema(InMessage);
        builder.StoreRefSchema(OutMessage);
    }
}