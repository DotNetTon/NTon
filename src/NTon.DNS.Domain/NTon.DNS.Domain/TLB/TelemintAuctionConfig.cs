using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;

namespace NTon.DNS.Domain.TLB;

public record TelemintAuctionConfig : VmStackSchema, IDeserializableVmStackSchema<TelemintAuctionConfig>
{
    public MsgAddress Beneficiar { get; init; } = MsgAddress.None;
    public Grams InitialMinBid { get; init; } = Grams.Zero;
    public Grams MaxBid { get; init; } = Grams.Zero;
    public Grams MinBidStep { get; init; } = Grams.Zero;
    public int MinExtendTime { get; init; }
    public int Duration { get; init; }

    /// <inheritdoc/>
    public TelemintAuctionConfig() { }

    /// <inheritdoc/>
    public TelemintAuctionConfig(ref VmStackReader reader) : base(ref reader)
    {
        Beneficiar = reader.LoadTLBSchema<MsgAddress>();
        InitialMinBid = reader.LoadGrams();
        MaxBid = reader.LoadGrams();
        MinBidStep = reader.LoadGrams();
        MinExtendTime = reader.LoadInteger<int>();
        Duration = reader.LoadInteger<int>();
    }
    public override void Serialize(ref VmStackWriter writer)
    {
        writer.StoreCellSlice(Beneficiar);
        writer.StoreGrams(InitialMinBid);
        writer.StoreGrams(MaxBid);
        writer.StoreGrams(MinBidStep);
        writer.StoreInteger(MinExtendTime);
        writer.StoreInteger(Duration);
    }
    public static TelemintAuctionConfig Deserialize(ref VmStackReader reader) => new(ref reader);
}