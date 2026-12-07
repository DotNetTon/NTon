using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_discard_tr$111 " +
    "in_msg:^MsgEnvelope " +
    "transaction_id:uint64 " +
    "fwd_fee:Grams " +
    "proof_delivered:^Cell " +
    "= InMsg"
)]
public record MsgDiscardTr : InMsg
{
    internal const byte OpCode = 0b111;

    [JsonPropertyName("in_msg")]
    public required MsgEnvelope InMessage { get; init; }

    [JsonPropertyName("transaction_id")]
    public ulong TransactionId { get; init; }

    [JsonPropertyName("fwd_fee")]
    public Grams FwdFee { get; init; } = Grams.Zero;

    [JsonPropertyName("proof_delivered")]
    public Cell ProofDelivered { get; init; } = Cell.Empty;

    /// <inheritdoc/>
    public MsgDiscardTr() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgDiscardTr(ref CellSlice slice) : base(ref slice)
    {
        InMessage = slice.LoadRef<MsgEnvelope>();
        TransactionId = slice.LoadUInt64();
        FwdFee = new(ref slice);
        ProofDelivered = slice.LoadRef();
    }
    public override int GetPayloadSize() => 67 + FwdFee.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 3); // msg_discard_tr$111
        builder.StoreRefSchema(InMessage);
        builder.StoreUInt64(TransactionId);
        builder.StoreSchema(FwdFee);
        builder.StoreRef(ProofDelivered);
    }
}