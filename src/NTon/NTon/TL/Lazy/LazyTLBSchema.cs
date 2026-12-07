using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Cells.Bag;

namespace NTon.TL.Lazy;

/// <inheritdoc/>
public class LazyTLBSchema<T> : LazyTLData<T>
    where T : IDeserializableTLBSchema<T>
{
    [JsonIgnore]
    public BoC? Boc { get; private set; }

    /// <inheritdoc/>
    public LazyTLBSchema(ref TLReader reader) : base(ref reader) { }

    /// <inheritdoc/>
    public LazyTLBSchema(T value) : base(value)
    {
        Boc = value.ToCell().ToBoC(new BoCParams { WithCrc = true });
        DataSize = Boc.GetPayloadSize();
    }
    public LazyTLBSchema(BoC boc) : base(boc.Load<T>())
    {
        Boc = boc;
        DataSize = boc.GetPayloadSize();
    }
    protected override T DeserializeValue(ReadOnlySpan<byte> bytes)
    {
        Boc = new(bytes);

        return Boc.Load<T>();
    }
    protected override void SerializeValue(ref TLWriter writer)
    {
        writer.Position = Boc!.ToBytes(writer.Data);
    }
}