using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a TON 16-bit unsigned integer.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<UInt16, ushort>))]
public class UInt16 : TLBInteger<ushort>, IParsableTonInteger<UInt16, ushort>, IDeserializableTLBSchema<UInt16>
{
    /// <inheritdoc/>
    public UInt16() { }

    /// <inheritdoc/>
    public UInt16(ushort value) : base(value) { }

    /// <inheritdoc/>
    public UInt16(ushort value, int bits) : base(value, bits) { }

    /// <inheritdoc/>
    public UInt16(ref CellSlice slice) : base(ref slice) { }
    public static UInt16 Deserialize(ref CellSlice slice) => new(ref slice);
    public static explicit operator ushort(UInt16 value) => value.Value;
    public static implicit operator UInt16(ushort value) => new(value);
}