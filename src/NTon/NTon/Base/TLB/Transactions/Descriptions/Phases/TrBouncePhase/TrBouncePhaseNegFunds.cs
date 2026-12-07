using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

[TLBSchema("tr_phase_bounce_negfunds$00 = TrBouncePhase")]
public record TrBouncePhaseNegFunds : TrBouncePhase
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static TrBouncePhaseNegFunds Instance { get; } = new();

    /// <inheritdoc/>
    public TrBouncePhaseNegFunds() { }
    public override int GetPayloadSize() => 2;
    public override void Serialize(ref CellBuilder builder)
        => builder.StoreUInt8(0b00, 2); // tr_phase_bounce_negfunds$00
}