using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a TON 16-bit signed integer.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<Int16, short>))]
public class Int16 : TLBInteger<short>, IParsableTonInteger<Int16, short>, IDeserializableTLBSchema<Int16>
{
    /// <inheritdoc/>
    public Int16() { }

    /// <inheritdoc/>
    public Int16(short value) : base(value) { }

    /// <inheritdoc/>
    public Int16(short value, int bits) : base(value, bits) { }

    /// <inheritdoc/>
    public Int16(ref CellSlice slice) : base(ref slice) { }
    public static Int16 Deserialize(ref CellSlice slice) => new(ref slice);
    public static explicit operator short(Int16 value) => value.Value;
    public static implicit operator Int16(short value) => new(value);
}