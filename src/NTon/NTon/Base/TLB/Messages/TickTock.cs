using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

[TLBSchema("tick_tock$_ tick:Bool tock:Bool = TickTock")]
public record TickTock : TLBSchema, IDeserializableTLBSchema<TickTock>
{
    [JsonPropertyName("tick")]
    public bool Tick { get; init; }

    [JsonPropertyName("tock")]
    public bool Tock { get; init; }

    /// <inheritdoc/>
    public TickTock() { }

    /// <inheritdoc/>
    public TickTock(ref CellSlice slice) : base(ref slice)
    {
        Tick = slice.LoadBit();
        Tock = slice.LoadBit();
    }
    public override int GetPayloadSize() => 2;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(Tick);
        builder.StoreBit(Tock);
    }
    public static TickTock Deserialize(ref CellSlice slice) => new(ref slice);
}