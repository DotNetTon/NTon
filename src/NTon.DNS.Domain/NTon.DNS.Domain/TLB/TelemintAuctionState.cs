using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;

namespace NTon.DNS.Domain.TLB;

public record TelemintAuctionState : VmStackSchema, IDeserializableVmStackSchema<TelemintAuctionState>
{
    public MsgAddress BidderAddress { get; init; } = MsgAddress.None;
    public Grams Bid { get; init; } = Grams.Zero;
    public int BidTime { get; init; }
    public Grams MinBid { get; init; } = Grams.Zero;
    public int EndTime { get; init; }

    /// <inheritdoc/>
    public TelemintAuctionState() { }

    /// <inheritdoc/>
    public TelemintAuctionState(ref VmStackReader reader) : base(ref reader)
    {
        BidderAddress = reader.LoadTLBSchema<MsgAddress>();
        Bid = reader.LoadGrams();
        BidTime = reader.LoadInteger<int>();
        MinBid = reader.LoadGrams();
        EndTime = reader.LoadInteger<int>();
    }
    public override void Serialize(ref VmStackWriter writer)
    {
        writer.StoreCellSlice(BidderAddress);
        writer.StoreGrams(Bid);
        writer.StoreInteger(BidTime);
        writer.StoreGrams(MinBid);
        writer.StoreInteger(EndTime);
    }
    public static TelemintAuctionState Deserialize(ref VmStackReader reader) => new(ref reader);
}