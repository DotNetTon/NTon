using NTon.TLB;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vmc_quit$1000 exit_code:int32 = VmCont")]
public record QuitCont : VmContinuation
{
    internal const byte OpCode = 0b1000;
    public int ExitCode { get; init; }

    /// <inheritdoc/>
    public QuitCont() { }

    /// <inheritdoc/>
    internal QuitCont(ref CellSlice slice) : base(ref slice) => ExitCode = slice.LoadInt32();
    public override int GetPayloadSize() => 36;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 4);
        builder.StoreInt32(ExitCode);
    }
}