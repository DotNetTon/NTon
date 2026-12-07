using NTon.TLB;

namespace NTon.Wallets.V4.TLB;

public abstract record WalletOperation : TLBSchema, IDeserializableTLBSchema<WalletOperation>
{
    /// <inheritdoc/>
    protected WalletOperation() { }

    /// <inheritdoc/>
    protected WalletOperation(ref CellSlice slice) : base(ref slice) { }
    public static WalletOperation Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            SimpleTransfer.OpCode => new SimpleTransfer(ref slice),
            DeployAndInstallPlugin.OpCode => new DeployAndInstallPlugin(ref slice),
            InstallPlugin.OpCode => new InstallPlugin(ref slice),
            RemovePlugin.OpCode => new RemovePlugin(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    SimpleTransfer.OpCode,
                    DeployAndInstallPlugin.OpCode,
                    InstallPlugin.OpCode,
                    RemovePlugin.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}