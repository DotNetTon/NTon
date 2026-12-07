using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_envelope_v2#5 " +
    "cur_addr:IntermediateAddress " +
    "next_addr:IntermediateAddress " +
    "fwd_fee_remaining:Grams " +
    "msg:^(Message Any) " +
    "emitted_lt:(Maybe uint64) " +
    "metadata:(Maybe MsgMetadata) " +
    "= MsgEnvelope"
)]
public record MsgEnvelopeV2 : MsgEnvelope
{
    internal const byte OpCode = 0x5;

    [JsonPropertyName("cur_addr")]
    public required IntermediateAddress CurrentAddress { get; init; }

    [JsonPropertyName("next_addr")]
    public required IntermediateAddress NextAddress { get; init; }

    [JsonPropertyName("fwd_fee_remaining")]
    public Grams FwdFeeRemaining { get; init; } = Grams.Zero;

    [JsonPropertyName("msg")]
    public required Message Message { get; init; }

    [JsonPropertyName("emitted_lt")]
    public ulong? EmittedLt { get; init; }

    [JsonPropertyName("metadata")]
    public MsgMetadata? Metadata { get; init; }

    private static readonly TLBDeserializer<ulong> LoadDelegate = (ref x) => x.LoadUInt64();
    private static readonly TLBSerializer<ulong> StoreDelegate = (ref x, value) => x.StoreUInt64(value);

    /// <inheritdoc/>
    public MsgEnvelopeV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgEnvelopeV2(ref CellSlice slice) : base(ref slice)
    {
        CurrentAddress = slice.Load<IntermediateAddress>();
        NextAddress = slice.Load<IntermediateAddress>();
        FwdFeeRemaining = new(ref slice);
        Message = slice.LoadRef<Message>();
        EmittedLt = slice.LoadMaybeValue(LoadDelegate);
        Metadata = slice.LoadMaybe<MsgMetadata>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreSchema(CurrentAddress);
        builder.StoreSchema(NextAddress);
        builder.StoreSchema(FwdFeeRemaining);
        builder.StoreRefSchema(Message);
        builder.StoreMaybeValue(EmittedLt, StoreDelegate);
        builder.StoreMaybe(Metadata);
    }
}