using System.Diagnostics.CodeAnalysis;
using NTon.TLB;

namespace NTon.Wallets.V4.TLB;

public record MsgInner : TLBSchema, IDeserializableTLBSchema<MsgInner>
{
    public uint WalletId { get; init; }
    public uint ValidUntil { get; init; }
    public uint SeqNo { get; init; }
    public required WalletOperation Operation { get; init; }

    /// <inheritdoc/>
    public MsgInner() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public MsgInner(ref CellSlice slice) : base(ref slice)
    {
        WalletId = slice.LoadUInt32();
        ValidUntil = slice.LoadUInt32();
        SeqNo = slice.LoadUInt32();
        Operation = slice.Load<WalletOperation>();
    }
    public override int GetPayloadSize() => 96 + Operation.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(WalletId);
        builder.StoreUInt32(ValidUntil);
        builder.StoreUInt32(SeqNo);
        builder.StoreSchema(Operation);
    }
    public static MsgInner Deserialize(ref CellSlice slice) => new(ref slice);
}