using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Transactions;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_export_new_defer$10100 out_msg:^MsgEnvelope transaction:^Transaction = OutMsg")]
public record MsgExportNewDeffered : OutMsg
{
    internal const byte OpCode = 0b10100;

    [JsonPropertyName("out_msg")]
    public required MsgEnvelope OutMessage { get; init; }

    [JsonPropertyName("transaction")]
    public required Transaction Transaction { get; init; }

    /// <inheritdoc/>
    public MsgExportNewDeffered() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgExportNewDeffered(ref CellSlice slice) : base(ref slice)
    {
        OutMessage = slice.LoadRef<MsgEnvelope>();
        Transaction = slice.LoadRef<Transaction>();
    }
    public override int GetPayloadSize() => 5;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 5); // msg_export_new_defer$10100
        builder.StoreRefSchema(OutMessage);
        builder.StoreRefSchema(Transaction);
    }
}