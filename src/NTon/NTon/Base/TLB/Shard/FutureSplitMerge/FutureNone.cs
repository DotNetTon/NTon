using NTon.TLB;

namespace NTon.Base.TLB.Shard;

[TLBSchema("fsm_none$0 = FutureSplitMerge")]
public record FutureNone : FutureSplitMerge
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static FutureNone Instance { get; } = new();

    /// <inheritdoc/>
    public FutureNone() { }
    public override int GetPayloadSize() => 1;
    public override void Serialize(ref CellBuilder builder) => builder.StoreBit(false);
}