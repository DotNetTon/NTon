using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Transactions;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_export_new$001 out_msg:^MsgEnvelope transaction:^Transaction = OutMsg")]
public record MsgExportNew : OutMsg
{
    internal const byte OpCode = 0b001;

    [JsonPropertyName("out_msg")]
    public required MsgEnvelope OutMessage { get; init; }

    [JsonPropertyName("transaction")]
    public required Transaction Transaction { get; init; }

    /// <inheritdoc/>
    public MsgExportNew() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgExportNew(ref CellSlice slice) : base(ref slice)
    {
        OutMessage = slice.LoadRef<MsgEnvelope>();
        Transaction = slice.LoadRef<Transaction>();
    }
    public override int GetPayloadSize() => 3;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 3); // msg_export_new$001
        builder.StoreRefSchema(OutMessage);
        builder.StoreRefSchema(Transaction);
    }
}