using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Query;
using NTon.TLB;

namespace NTon.Wallets.V4.TLB;

public record RemovePlugin : WalletOperation, IQuerySchema
{
    internal const byte OpCode = 0x03;
    public required PluginAddress Address { get; init; }
    public Coins Amount { get; init; } = Coins.Zero;
    public ulong QueryId { get; init; }

    /// <inheritdoc/>
    public RemovePlugin() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal RemovePlugin(ref CellSlice slice) : base(ref slice)
    {
        Address = new(ref slice);
        Amount = new(ref slice);
        QueryId = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 72 + Address.GetPayloadSize() + Amount.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreSchema(Address);
        builder.StoreSchema(Amount);
        builder.StoreUInt64(QueryId);
    }
}