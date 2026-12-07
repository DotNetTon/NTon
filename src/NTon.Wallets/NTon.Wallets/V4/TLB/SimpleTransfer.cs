using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Messages;
using NTon.TLB;

namespace NTon.Wallets.V4.TLB;

public record SimpleTransfer : WalletOperation
{
    internal const byte OpCode = 0x00;
    public required IReadOnlyList<Transfer> Transfers { get; init; }

    /// <inheritdoc/>
    public SimpleTransfer() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal SimpleTransfer(ref CellSlice slice) : base(ref slice)
    {
        Transfer[] transfers = new Transfer[slice.RefsAvailable];

        for (int i = 0; i < transfers.Length; i++)
            transfers[i] = new Transfer(ref slice);

        Transfers = transfers.AsReadOnly();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);

        for (int i = 0, count = Transfers.Count; i < count; i++)
            Transfers[i].Serialize(ref builder);
    }
    public virtual bool Equals(SimpleTransfer? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return Transfers.SequenceEqual(other.Transfers);
    }
    public override int GetHashCode() => base.GetHashCode();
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