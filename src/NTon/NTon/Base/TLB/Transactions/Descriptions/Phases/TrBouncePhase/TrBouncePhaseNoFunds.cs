using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Storage;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

[TLBSchema("tr_phase_bounce_nofunds$01 " +
    "msg_size:StorageUsed " +
    "req_fwd_fees:Grams " +
    "= TrBouncePhase"
)]
public record TrBouncePhaseNoFunds : TrBouncePhase
{
    [JsonPropertyName("msg_size")]
    public required StorageUsed MsgSize { get; init; }

    [JsonPropertyName("req_fwd_fees")]
    public Grams ReqFwdFees { get; init; } = Grams.Zero;

    /// <inheritdoc/>
    public TrBouncePhaseNoFunds() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal TrBouncePhaseNoFunds(ref CellSlice slice) : base(ref slice)
    {
        MsgSize = new(ref slice);
        ReqFwdFees = new(ref slice);
    }
    public override int GetPayloadSize() => 2 + MsgSize.GetPayloadSize() + ReqFwdFees.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(0b01, 2); // tr_phase_bounce_nofunds$01
        builder.StoreSchema(MsgSize);
        builder.StoreSchema(ReqFwdFees);
    }
}