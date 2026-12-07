using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_export_deq_imm$100 out_msg:^MsgEnvelope reimport:^InMsg = OutMsg")]
public record MsgExportDeqImm : OutMsg
{
    internal const byte OpCode = 0b100;

    [JsonPropertyName("out_msg")]
    public required MsgEnvelope OutMessage { get; init; }

    [JsonPropertyName("reimport")]
    public required InMsg ReImport { get; init; }

    /// <inheritdoc/>
    public MsgExportDeqImm() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgExportDeqImm(ref CellSlice slice) : base(ref slice)
    {
        OutMessage = slice.LoadRef<MsgEnvelope>();
        ReImport = slice.LoadRef<InMsg>();
    }
    public override int GetPayloadSize() => 3;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 3); // msg_export_deq_imm$100
        builder.StoreRefSchema(OutMessage);
        builder.StoreRefSchema(ReImport);
    }
}