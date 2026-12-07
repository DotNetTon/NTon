using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a TON 64-bit unsigned integer.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<UInt64, ulong>))]
public class UInt64 : TLBInteger<ulong>, IParsableTonInteger<UInt64, ulong>, IDeserializableTLBSchema<UInt64>
{
    /// <inheritdoc/>
    public UInt64() { }

    /// <inheritdoc/>
    public UInt64(ulong value) : base(value) { }

    /// <inheritdoc/>
    public UInt64(ulong value, int bits) : base(value, bits) { }

    /// <inheritdoc/>
    public UInt64(ref CellSlice slice) : base(ref slice) { }
    public static UInt64 Deserialize(ref CellSlice slice) => new(ref slice);
    public static explicit operator ulong(UInt64 value) => value.Value;
    public static implicit operator UInt64(ulong value) => new(value);
}