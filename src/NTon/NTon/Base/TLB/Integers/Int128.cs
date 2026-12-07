using System.Text.Json.Serialization;
using NTon.TLB;
using NativeInt128 = System.Int128;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a TON 128-bit signed integer.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<Int128, NativeInt128>))]
public class Int128 :
    TLBInteger<NativeInt128>,
    IParsableTonInteger<Int128, NativeInt128>,
    IDeserializableTLBSchema<Int128>
{
    /// <inheritdoc/>
    public Int128() { }

    /// <inheritdoc/>
    public Int128(NativeInt128 value) : base(value) { }

    /// <inheritdoc/>
    public Int128(NativeInt128 value, int bits) : base(value, bits) { }

    /// <inheritdoc/>
    public Int128(ref CellSlice slice) : base(ref slice) { }
    public static Int128 Deserialize(ref CellSlice slice) => new(ref slice);
    public static explicit operator NativeInt128(Int128 value) => value.Value;
    public static implicit operator Int128(NativeInt128 value) => new(value);
}