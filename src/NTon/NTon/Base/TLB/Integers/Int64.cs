using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a TON 64-bit signed integer.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<Int64, long>))]
public class Int64 : TLBInteger<long>, IParsableTonInteger<Int64, long>, IDeserializableTLBSchema<Int64>
{
    /// <inheritdoc/>
    public Int64() { }

    /// <inheritdoc/>
    public Int64(long value) : base(value) { }

    /// <inheritdoc/>
    public Int64(long value, int bits) : base(value, bits) { }

    /// <inheritdoc/>
    public Int64(ref CellSlice slice) : base(ref slice) { }
    public static Int64 Deserialize(ref CellSlice slice) => new(ref slice);
    public static explicit operator long(Int64 value) => value.Value;
    public static implicit operator Int64(long value) => new(value);
}