using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Wallets.V4.TLB;

public record InstallPlugin : WalletOperation, IQuerySchema
{
    internal const byte OpCode = 0x02;
    public required PluginAddress Address { get; init; }
    public Grams Amount { get; init; } = Grams.Zero;
    public ulong QueryId { get; init; }

    /// <inheritdoc/>
    public InstallPlugin() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal InstallPlugin(ref CellSlice slice) : base(ref slice)
    {
        Address = new(ref slice);
        Amount = new(ref slice);
        QueryId = slice.LoadUInt64();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(Address);
        builder.StoreSchema(Amount);
        builder.StoreUInt64(QueryId);
    }
}