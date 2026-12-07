using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_export_tr_req$111 out_msg:^MsgEnvelope imported:^InMsg = OutMsg")]
public record MsgExportTrReq : OutMsg
{
    internal const byte OpCode = 0b111;

    [JsonPropertyName("out_msg")]
    public required MsgEnvelope OutMessage { get; init; }

    [JsonPropertyName("imported")]
    public required InMsg Imported { get; init; }

    /// <inheritdoc/>
    public MsgExportTrReq() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgExportTrReq(ref CellSlice slice) : base(ref slice)
    {
        OutMessage = slice.LoadRef<MsgEnvelope>();
        Imported = slice.LoadRef<InMsg>();
    }
    public override int GetPayloadSize() => 3;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 3); // msg_export_tr_req$111
        builder.StoreRefSchema(OutMessage);
        builder.StoreRefSchema(Imported);
    }
}