using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.MessageQueue;

[TLBSchema("msg_import_tr$101 in_msg:^MsgEnvelope out_msg:^MsgEnvelope transit_fee:Grams = InMsg")]
public record MsgImportTr : InMsg
{
    internal const byte OpCode = 0b101;

    [JsonPropertyName("in_msg")]
    public required MsgEnvelope InMessage { get; init; }

    [JsonPropertyName("out_msg")]
    public required MsgEnvelope OutMessage { get; init; }

    [JsonPropertyName("transit_fee")]
    public Grams TransitFee { get; init; } = Grams.Zero;

    /// <inheritdoc/>
    public MsgImportTr() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal MsgImportTr(ref CellSlice slice) : base(ref slice)
    {
        InMessage = slice.LoadRef<MsgEnvelope>();
        OutMessage = slice.LoadRef<MsgEnvelope>();
        TransitFee = new(ref slice);
    }
    public override int GetPayloadSize() => 3 + TransitFee.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 3); // msg_import_tr$101
        builder.StoreRefSchema(InMessage);
        builder.StoreRefSchema(OutMessage);
        builder.StoreSchema(TransitFee);
    }
}