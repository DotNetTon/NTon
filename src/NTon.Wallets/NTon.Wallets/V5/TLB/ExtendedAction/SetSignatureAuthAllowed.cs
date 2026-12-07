using NTon.TLB;

namespace NTon.Wallets.V5.TLB;

[TLBSchema("action_set_signature_auth_allowed#04 allowed:(## 1) = ExtendedAction")]
public record SetSignatureAuthAllowed : ExtendedAction
{
    internal const byte OpCode = 0x04;
    public bool Allowed { get; init; }

    /// <inheritdoc/>
    public SetSignatureAuthAllowed() { }

    /// <inheritdoc/>
    internal SetSignatureAuthAllowed(ref CellSlice slice) : base(ref slice) => Allowed = slice.LoadBit();
    public override int GetPayloadSize() => 9;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreBit(Allowed);
    }
}