using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Storage;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

[TLBSchema("tr_phase_bounce_ok$1 " +
    "msg_size:StorageUsed " +
    "msg_fees:Grams " +
    "fwd_fees:Grams " +
    "= TrBouncePhase"
)]
public record TrBouncePhaseOk : TrBouncePhase
{
    [JsonPropertyName("msg_size")]
    public required StorageUsed MsgSize { get; init; }

    [JsonPropertyName("msg_fees")]
    public Grams MsgFees { get; init; } = Grams.Zero;

    [JsonPropertyName("fwd_fees")]
    public Grams FwdFees { get; init; } = Grams.Zero;

    /// <inheritdoc/>
    public TrBouncePhaseOk() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal TrBouncePhaseOk(ref CellSlice slice) : base(ref slice)
    {
        MsgSize = new(ref slice);
        MsgFees = new(ref slice);
        FwdFees = new(ref slice);
    }
    public override int GetPayloadSize()
        => 1 + MsgSize.GetPayloadSize() + MsgFees.GetPayloadSize() + FwdFees.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(true); // tr_phase_bounce_ok$1
        builder.StoreSchema(MsgSize);
        builder.StoreSchema(MsgFees);
        builder.StoreSchema(FwdFees);
    }
}