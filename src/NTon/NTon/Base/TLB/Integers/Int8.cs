using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a TON 8-bit signed integer.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<Int8, sbyte>))]
public class Int8 : TLBInteger<sbyte>, IParsableTonInteger<Int8, sbyte>, IDeserializableTLBSchema<Int8>
{
    /// <inheritdoc/>
    public Int8() { }

    /// <inheritdoc/>
    public Int8(sbyte value) : base(value) { }

    /// <inheritdoc/>
    public Int8(sbyte value, int bits) : base(value, bits) { }

    /// <inheritdoc/>
    public Int8(ref CellSlice slice) : base(ref slice) { }
    public static Int8 Deserialize(ref CellSlice slice) => new(ref slice);
    public static explicit operator sbyte(Int8 value) => value.Value;
    public static implicit operator Int8(sbyte value) => new(value);
}