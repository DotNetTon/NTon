using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Shard;

[TLBSchema("depth_balance$_ " +
    "split_depth:(#<= 30) " +
    "balance:CurrencyCollection " +
    "= DepthBalanceInfo"
)]
public record DepthBalanceInfo : TLBSchema, IDeserializableTLBSchema<DepthBalanceInfo>
{
    private const int SplitDepthLength = 5;

    [JsonPropertyName("split_depth")]
    public byte SplitDepth
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 30, nameof(SplitDepth));

            field = value;
        }
    }

    [JsonPropertyName("balance")]
    public CurrencyCollection Balance { get; init; } = CurrencyCollection.Zero;

    /// <inheritdoc/>
    public DepthBalanceInfo() { }

    /// <inheritdoc/>
    public DepthBalanceInfo(ref CellSlice slice) : base(ref slice)
    {
        SplitDepth = slice.LoadUInt8(SplitDepthLength);
        Balance = new(ref slice);
    }
    public override int GetPayloadSize() => SplitDepthLength + Balance.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(SplitDepth, SplitDepthLength);
        builder.StoreSchema(Balance);
    }
    public static DepthBalanceInfo Deserialize(ref CellSlice slice) => new(ref slice);
}