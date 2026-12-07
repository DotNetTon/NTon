using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Transactions;

/// <summary>
/// If the computing phase has been skipped, possible reasons include.
/// </summary>
[TLBSchema("tr_phase_compute_skipped$0 reason:ComputeSkipReason = TrComputePhase")]
public record TrComputePhaseSkipped : TrComputePhase
{
    internal const bool OpCode = false;

    /// <summary>
    /// The reason.
    /// </summary>
    [JsonPropertyName("reason")]
    public ComputeSkipReason Reason { get; init; }

    /// <inheritdoc/>
    public TrComputePhaseSkipped() { }

    /// <inheritdoc/>
    internal TrComputePhaseSkipped(ref CellSlice slice) : base(ref slice) => Reason = slice.LoadComputeSkipReason();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(OpCode);
        builder.StoreComputeSkipReason(Reason);
    }
}