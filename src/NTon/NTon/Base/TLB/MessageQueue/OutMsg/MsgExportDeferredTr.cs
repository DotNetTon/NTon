using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_export_deferred_tr$10101 out_msg:^MsgEnvelope imported:^InMsg = OutMsg")]
public record MsgExportDeferredTr : OutMsg
{
    internal const byte OpCode = 0b10101;

    [JsonPropertyName("out_msg")]
    public required MsgEnvelope OutMessage { get; init; }

    [JsonPropertyName("imported")]
    public required InMsg Imported { get; init; }

    /// <inheritdoc/>
    public MsgExportDeferredTr() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgExportDeferredTr(ref CellSlice slice) : base(ref slice)
    {
        OutMessage = slice.LoadRef<MsgEnvelope>();
        Imported = slice.LoadRef<InMsg>();
    }
    public override int GetPayloadSize() => 5;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 5); // msg_export_deferred_tr$10101
        builder.StoreRefSchema(OutMessage);
        builder.StoreRefSchema(Imported);
    }
}