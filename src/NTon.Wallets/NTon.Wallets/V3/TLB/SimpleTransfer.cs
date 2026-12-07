using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Wallets.V3.TLB;

public record SimpleTransfer : TLBSchema, IDeserializableTLBSchema<SimpleTransfer>
{
    public uint WalletId { get; init; }
    public uint ValidUntil { get; init; }
    public uint SeqNo { get; init; }
    public required IReadOnlyList<Transfer> Transfers { get; init; }

    /// <inheritdoc/>
    public SimpleTransfer() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public SimpleTransfer(ref CellSlice slice) : base(ref slice)
    {
        WalletId = slice.LoadUInt32();
        ValidUntil = slice.LoadUInt32();
        SeqNo = slice.LoadUInt32();

        Transfer[] transfers = new Transfer[slice.RefsAvailable];

        for (int i = 0; i < transfers.Length; i++)
            transfers[i] = new Transfer(ref slice);

        Transfers = transfers.AsReadOnly();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt32(WalletId);
        builder.StoreUInt32(ValidUntil);
        builder.StoreUInt32(SeqNo);

        for (int i = 0, count = Transfers.Count; i < count; i++)
            Transfers[i].Serialize(ref builder);
    }
    public virtual bool Equals(SimpleTransfer? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return
            WalletId.Equals(other.WalletId) &&
            ValidUntil.Equals(other.ValidUntil) &&
            SeqNo.Equals(other.SeqNo) &&
            Transfers.SequenceEqual(other.Transfers);
    }
    public override int GetHashCode() => base.GetHashCode();
    public static SimpleTransfer Deserialize(ref CellSlice slice) => new(ref slice);
    public record Transfer : TLBSchema
    {
        public MessageMode Mode { get; init; }
        public required MessageRelaxed Data { get; init; }

        /// <inheritdoc/>
        public Transfer() { }

        /// <inheritdoc/>
        [SetsRequiredMembers]
        public Transfer(ref CellSlice slice)
        {
            Mode = (MessageMode)slice.LoadUInt8();
            Data = slice.LoadRef<MessageRelaxed>();
        }
        public override int GetPayloadSize() => 8;
        public override void Serialize(ref CellBuilder builder)
        {
            builder.StoreUInt8((byte)Mode);
            builder.StoreRefSchema(Data);
        }
    }
}