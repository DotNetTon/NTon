using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a TON 32-bit unsigned integer.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<UInt32, uint>))]
public class UInt32 : TLBInteger<uint>, IParsableTonInteger<UInt32, uint>, IDeserializableTLBSchema<UInt32>
{
    /// <inheritdoc/>
    public UInt32() { }

    /// <inheritdoc/>
    public UInt32(uint value) : base(value) { }

    /// <inheritdoc/>
    public UInt32(uint value, int bits) : base(value, bits) { }

    /// <inheritdoc/>
    public UInt32(ref CellSlice slice) : base(ref slice) { }
    public static UInt32 Deserialize(ref CellSlice slice) => new(ref slice);
    public static explicit operator uint(UInt32 value) => value.Value;
    public static implicit operator UInt32(uint value) => new(value);
}