using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_discard_fin$110 in_msg:^MsgEnvelope transaction_id:uint64 fwd_fee:Grams = InMsg")]
public record MsgDiscardFin : InMsg
{
    internal const byte OpCode = 0b110;

    [JsonPropertyName("in_msg")]
    public required MsgEnvelope InMessage { get; init; }

    [JsonPropertyName("transaction_id")]
    public ulong TransactionId { get; init; }

    [JsonPropertyName("fwd_fee")]
    public Grams FwdFee { get; init; } = Grams.Zero;

    /// <inheritdoc/>
    public MsgDiscardFin() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgDiscardFin(ref CellSlice slice) : base(ref slice)
    {
        InMessage = slice.LoadRef<MsgEnvelope>();
        TransactionId = slice.LoadUInt64();
        FwdFee = new(ref slice);
    }
    public override int GetPayloadSize() => 67 + FwdFee.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 3); // msg_discard_fin$110
        builder.StoreRefSchema(InMessage);
        builder.StoreUInt64(TransactionId);
        builder.StoreSchema(FwdFee);
    }
}