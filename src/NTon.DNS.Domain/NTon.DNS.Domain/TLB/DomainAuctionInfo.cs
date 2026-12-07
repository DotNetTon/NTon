using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;

namespace NTon.DNS.Domain.TLB;

public record DomainAuctionInfo : VmStackSchema, IDeserializableVmStackSchema<DomainAuctionInfo>
{
    public MsgAddress? MaxBidAddress { get; init; }
    public Grams MaxBidAmount { get; init; } = Grams.Zero;
    public uint AuctionEndTime { get; init; }

    /// <inheritdoc/>
    public DomainAuctionInfo() { }

    /// <inheritdoc/>
    public DomainAuctionInfo(ref VmStackReader reader) : base(ref reader)
    {
        MaxBidAddress = reader.LoadMaybe<MsgAddress>();
        MaxBidAmount = reader.LoadGrams();
        AuctionEndTime = reader.LoadInteger<uint>();
    }
    public override void Serialize(ref VmStackWriter writer)
    {
        writer.StoreCellSlice(MaxBidAddress);
        writer.StoreCoins(MaxBidAmount);
        writer.StoreInteger(AuctionEndTime);
    }
    public static DomainAuctionInfo Deserialize(ref VmStackReader reader) => new(ref reader);
}