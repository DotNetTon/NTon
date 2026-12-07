using System.Text.Json.Serialization;
using NTon.TLB;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.Base.TLB.Integers;

/// <summary>
/// Represents a TON 256-bit unsigned integer.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<UInt256, NativeUInt256>))]
public class UInt256 :
    TLBInteger<NativeUInt256>,
    IParsableTonInteger<UInt256, NativeUInt256>,
    IDeserializableTLBSchema<UInt256>
{
    /// <inheritdoc/>
    public UInt256() { }

    /// <inheritdoc/>
    public UInt256(NativeUInt256 value) : base(value) { }

    /// <inheritdoc/>
    public UInt256(NativeUInt256 value, int bits) : base(value, bits) { }

    /// <inheritdoc/>
    public UInt256(ref CellSlice slice) : base(ref slice) { }
    public static UInt256 Deserialize(ref CellSlice slice) => new(ref slice);
    public static explicit operator NativeUInt256(UInt256 value) => value.Value;
    public static implicit operator UInt256(NativeUInt256 value) => new(value);
}