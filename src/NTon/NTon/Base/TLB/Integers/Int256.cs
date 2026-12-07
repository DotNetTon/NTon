using System.Text.Json.Serialization;
using NTon.TLB;
using NativeInt256 = MissingValues.Int256;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a TON 256-bit signed integer.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<Int256, NativeInt256>))]
public class Int256 :
    TLBInteger<NativeInt256>,
    IParsableTonInteger<Int256, NativeInt256>,
    IDeserializableTLBSchema<Int256>
{
    /// <inheritdoc/>
    public Int256() { }

    /// <inheritdoc/>
    public Int256(NativeInt256 value) : base(value) { }

    /// <inheritdoc/>
    public Int256(NativeInt256 value, int bits) : base(value, bits) { }

    /// <inheritdoc/>
    public Int256(ref CellSlice slice) : base(ref slice) { }
    public static Int256 Deserialize(ref CellSlice slice) => new(ref slice);
    public static explicit operator NativeInt256(Int256 value) => value.Value;
    public static implicit operator Int256(NativeInt256 value) => new(value);
}