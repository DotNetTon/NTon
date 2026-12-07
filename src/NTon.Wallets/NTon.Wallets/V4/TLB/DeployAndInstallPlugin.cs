using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Wallets.V4.TLB;

public record DeployAndInstallPlugin : WalletOperation
{
    internal const byte OpCode = 0x01;
    public sbyte Workchain { get; init; }
    public Grams Balance { get; init; } = Grams.Zero;
    public required StateInit StateInit { get; init; }
    public ITLBSchema Body { get; init; } = Any.Empty;

    /// <inheritdoc/>
    public DeployAndInstallPlugin() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal DeployAndInstallPlugin(ref CellSlice slice) : base(ref slice)
    {
        Workchain = slice.LoadInt8();
        Balance = new(ref slice);
        StateInit = slice.LoadRef<StateInit>();
        Body = slice.LoadRef<Any>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreInt8(Workchain);
        builder.StoreSchema(Balance);
        builder.StoreRefSchema(StateInit);
        builder.StoreRefSchema(Body);
    }
}