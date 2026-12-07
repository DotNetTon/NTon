using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a TON 8-bit unsigned integer.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<UInt8, byte>))]
public class UInt8 : TLBInteger<byte>, IParsableTonInteger<UInt8, byte>, IDeserializableTLBSchema<UInt8>
{
    /// <inheritdoc/>
    public UInt8() { }

    /// <inheritdoc/>
    public UInt8(byte value) : base(value) { }

    /// <inheritdoc/>
    public UInt8(byte value, int bits) : base(value, bits) { }

    /// <inheritdoc/>
    public UInt8(ref CellSlice slice) : base(ref slice) { }
    public static UInt8 Deserialize(ref CellSlice slice) => new(ref slice);
    public static explicit operator byte(UInt8 value) => value.Value;
    public static implicit operator UInt8(byte value) => new(value);
}