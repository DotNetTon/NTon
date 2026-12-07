using NTon.TLB;

namespace NTon.Wallets.V5.TLB;

public abstract record ExtendedAction : TLBSchema, IDeserializableTLBSchema<ExtendedAction>
{
    /// <inheritdoc/>
    protected ExtendedAction() { }

    /// <inheritdoc/>
    protected ExtendedAction(ref CellSlice slice) : base(ref slice) { }
    public static ExtendedAction Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            AddExtension.OpCode => new AddExtension(ref slice),
            DeleteExtension.OpCode => new DeleteExtension(ref slice),
            SetSignatureAuthAllowed.OpCode => new SetSignatureAuthAllowed(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    AddExtension.OpCode,
                    DeleteExtension.OpCode,
                    SetSignatureAuthAllowed.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}