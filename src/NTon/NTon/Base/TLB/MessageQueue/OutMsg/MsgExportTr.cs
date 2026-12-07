using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_export_tr$011 out_msg:^MsgEnvelope imported:^InMsg = OutMsg")]
public record MsgExportTr : OutMsg
{
    internal const byte OpCode = 0b011;

    [JsonPropertyName("out_msg")]
    public required MsgEnvelope OutMessage { get; init; }

    [JsonPropertyName("imported")]
    public required InMsg Imported { get; init; }

    /// <inheritdoc/>
    public MsgExportTr() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgExportTr(ref CellSlice slice) : base(ref slice)
    {
        OutMessage = slice.LoadRef<MsgEnvelope>();
        Imported = slice.LoadRef<InMsg>();
    }
    public override int GetPayloadSize() => 3;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 3); // msg_export_tr$011
        builder.StoreRefSchema(OutMessage);
        builder.StoreRefSchema(Imported);
    }
}