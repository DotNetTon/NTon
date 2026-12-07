using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Wallets.V5.TLB;

[TLBSchema("action_add_ext#02 addr:MsgAddressInt = ExtendedAction")]
public record AddExtension : ExtendedAction
{
    internal const byte OpCode = 0x02;
    public required MsgAddressInt Address { get; init; }

    /// <inheritdoc/>
    public AddExtension() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal AddExtension(ref CellSlice slice) : base(ref slice) => Address = slice.Load<MsgAddressInt>();
    public override int GetPayloadSize() => 8 + Address.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(Address);
    }
}