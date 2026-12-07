using System.Text.Json.Serialization;
using NTon.TLB;
using NativeUInt128 = System.UInt128;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a TON 128-bit unsigned integer.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<UInt128, NativeUInt128>))]
public class UInt128 :
    TLBInteger<NativeUInt128>,
    IParsableTonInteger<UInt128, NativeUInt128>,
    IDeserializableTLBSchema<UInt128>
{
    /// <inheritdoc/>
    public UInt128() { }

    /// <inheritdoc/>
    public UInt128(NativeUInt128 value) : base(value) { }

    /// <inheritdoc/>
    public UInt128(NativeUInt128 value, int bits) : base(value, bits) { }

    /// <inheritdoc/>
    public UInt128(ref CellSlice slice) : base(ref slice) { }
    public static UInt128 Deserialize(ref CellSlice slice) => new(ref slice);
    public static explicit operator NativeUInt128(UInt128 value) => value.Value;
    public static implicit operator UInt128(NativeUInt128 value) => new(value);
}