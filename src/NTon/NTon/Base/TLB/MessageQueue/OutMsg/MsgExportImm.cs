using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Transactions;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_export_imm$010 out_msg:^MsgEnvelope transaction:^Transaction reimport:^InMsg = OutMsg")]
public record MsgExportImm : OutMsg
{
    internal const byte OpCode = 0b010;

    [JsonPropertyName("out_msg")]
    public required MsgEnvelope OutMessage { get; init; }

    [JsonPropertyName("transaction")]
    public required Transaction Transaction { get; init; }

    [JsonPropertyName("reimport")]
    public required InMsg ReImport { get; init; }

    /// <inheritdoc/>
    public MsgExportImm() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgExportImm(ref CellSlice slice) : base(ref slice)
    {
        OutMessage = slice.LoadRef<MsgEnvelope>();
        Transaction = slice.LoadRef<Transaction>();
        ReImport = slice.LoadRef<InMsg>();
    }
    public override int GetPayloadSize() => 3;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 3); // msg_export_imm$010
        builder.StoreRefSchema(OutMessage);
        builder.StoreRefSchema(Transaction);
        builder.StoreRefSchema(ReImport);
    }
}