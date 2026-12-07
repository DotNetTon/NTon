using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Base.TLB.OutActions;

[TLBSchema(0x26FA1DD4, "action_change_library#26fa1dd4 mode:(## 7) libref:LibRef = OutAction")]
public record ActionChangeLibrary :
    OpCodeTLBSchema<ActionChangeLibrary>,
    IOutAction,
    IDeserializableTLBSchema<ActionChangeLibrary>
{
    public MessageMode Mode { get; init; }
    public required LibRef LibRef { get; init; }

    /// <inheritdoc/>
    public ActionChangeLibrary() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal ActionChangeLibrary(ref CellSlice slice)
    {
        Mode = (MessageMode)slice.LoadUInt8(7);
        LibRef = slice.Load<LibRef>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt8((byte)Mode, 7);
        builder.StoreSchema(LibRef);
    }
    public static ActionChangeLibrary Deserialize(ref CellSlice slice) => new(ref slice);
}