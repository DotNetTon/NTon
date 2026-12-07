using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Transactions;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_import_ext$000 msg:^(Message Any) transaction:^Transaction = InMsg")]
public record MsgImportExt : InMsg
{
    internal const byte OpCode = 0b000;

    [JsonPropertyName("msg")]
    public required Message Message { get; init; }

    [JsonPropertyName("transaction")]
    public required Transaction Transaction { get; init; }

    /// <inheritdoc/>
    public MsgImportExt() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgImportExt(ref CellSlice slice) : base(ref slice)
    {
        Message = slice.LoadRef<Message>();
        Transaction = slice.LoadRef<Transaction>();
    }
    public override int GetPayloadSize() => 3;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 3); // msg_import_ext$000
        builder.StoreRefSchema(Message);
        builder.StoreRefSchema(Transaction);
    }
}