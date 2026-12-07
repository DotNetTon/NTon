using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a TON 32-bit signed integer.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<Int32, int>))]
public class Int32 : TLBInteger<int>, IParsableTonInteger<Int32, int>, IDeserializableTLBSchema<Int32>
{
    /// <inheritdoc/>
    public Int32() { }

    /// <inheritdoc/>
    public Int32(int value) : base(value) { }

    /// <inheritdoc/>
    public Int32(int value, int bits) : base(value, bits) { }

    /// <inheritdoc/>
    public Int32(ref CellSlice slice) : base(ref slice) { }
    public static Int32 Deserialize(ref CellSlice slice) => new(ref slice);
    public static explicit operator int(Int32 value) => value.Value;
    public static implicit operator Int32(int value) => new(value);
}