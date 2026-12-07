using NTon.TLB;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vmc_quit_exc$1001 = VmCont")]
public record ExcQuitCont : VmContinuation
{
    internal const byte OpCode = 0b1001;

    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static ExcQuitCont Instance { get; } = new();

    /// <inheritdoc/>
    public ExcQuitCont() { }
    public override int GetPayloadSize() => 4;
    public override void Serialize(ref CellBuilder builder) => builder.StoreUInt8(OpCode, 4);
}