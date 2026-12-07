using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Base.TLB.Stack;

[TLBSchema("vm_ctl_data$_ " +
    "nargs:(Maybe uint13) " +
    "stack:(Maybe VmStack) " +
    "save:VmSaveList " +
    "cp:(Maybe int16) " +
    "= VmControlData"
)]
public record VmControlData : TLBSchema, IDeserializableTLBSchema<VmControlData>
{
    public ushort? Nargs { get; init; }
    public VmStack? Stack { get; init; }
    public required VmSaveList Save { get; init; }

    /// <summary>
    /// A special signed 16-bit integer value that selects the way the next TVM opcode will be decoded.
    /// For example, future versions of TVM might use different codepages to add new opcodes while preserving backward compatibility.
    /// </summary>
    public ushort? CodePage { get; init; }

    private static readonly TLBDeserializer<ushort> LoadDelegateNargs = (ref x) => x.LoadUInt16(13);
    private static readonly TLBSerializer<ushort> StoreDelegateNargs = (ref x, value) => x.StoreUInt16(value, 13);
    private static readonly TLBDeserializer<ushort> LoadDelegateNCodePage = (ref x) => x.LoadUInt16();
    private static readonly TLBSerializer<ushort> StoreDelegateCodePage = (ref x, value) => x.StoreUInt16(value);

    /// <inheritdoc/>
    public VmControlData() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public VmControlData(ref CellSlice slice) : base()
    {
        Nargs = slice.LoadMaybeValue(LoadDelegateNargs);
        Stack = slice.LoadMaybe<VmStack>();
        Save = new(ref slice);
        CodePage = slice.LoadMaybeValue(LoadDelegateNCodePage);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreMaybeValue(Nargs, StoreDelegateNargs);
        builder.StoreMaybe(Stack);
        builder.StoreSchema(Save);
        builder.StoreMaybeValue(CodePage, StoreDelegateCodePage);
    }
    public static VmControlData Deserialize(ref CellSlice slice) => new(ref slice);
}