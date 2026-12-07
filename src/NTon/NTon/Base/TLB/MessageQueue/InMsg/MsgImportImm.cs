using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Transactions;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_import_imm$011 in_msg:^MsgEnvelope transaction:^Transaction fwd_fee:Grams = InMsg")]
public record MsgImportImm : InMsg
{
    internal const byte OpCode = 0b011;

    [JsonPropertyName("in_msg")]
    public required MsgEnvelope InMessage { get; init; }

    [JsonPropertyName("transaction")]
    public required Transaction Transaction { get; init; }

    [JsonPropertyName("fwd_fee")]
    public Grams FwdFee { get; init; } = Grams.Zero;

    /// <inheritdoc/>
    public MsgImportImm() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgImportImm(ref CellSlice slice) : base(ref slice)
    {
        InMessage = slice.LoadRef<MsgEnvelope>();
        Transaction = slice.LoadRef<Transaction>();
        FwdFee = new(ref slice);
    }
    public override int GetPayloadSize() => 3 + FwdFee.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 3); // msg_import_imm$011
        builder.StoreRefSchema(InMessage);
        builder.StoreRefSchema(Transaction);
        builder.StoreSchema(FwdFee);
    }
}