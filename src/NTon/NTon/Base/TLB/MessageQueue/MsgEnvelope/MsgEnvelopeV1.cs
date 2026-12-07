using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_envelope#4 " +
    "cur_addr:IntermediateAddress " +
    "next_addr:IntermediateAddress " +
    "fwd_fee_remaining:Grams " +
    "msg:^(Message Any) " +
    "= MsgEnvelope"
)]
public record MsgEnvelopeV1 : MsgEnvelope
{
    internal const byte OpCode = 0x4;

    [JsonPropertyName("cur_addr")]
    public required IntermediateAddress CurrentAddress { get; init; }

    [JsonPropertyName("next_addr")]
    public required IntermediateAddress NextAddress { get; init; }

    [JsonPropertyName("fwd_fee_remaining")]
    public Grams FwdFeeRemaining { get; init; } = Grams.Zero;

    [JsonPropertyName("msg")]
    public required Message Message { get; init; }

    /// <inheritdoc/>
    public MsgEnvelopeV1() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgEnvelopeV1(ref CellSlice slice) : base(ref slice)
    {
        CurrentAddress = slice.Load<IntermediateAddress>();
        NextAddress = slice.Load<IntermediateAddress>();
        FwdFeeRemaining = new(ref slice);
        Message = slice.LoadRef<Message>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreSchema(CurrentAddress);
        builder.StoreSchema(NextAddress);
        builder.StoreSchema(FwdFeeRemaining);
        builder.StoreRefSchema(Message);
    }
}