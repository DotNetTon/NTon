using System.Text.Json.Serialization;
using NTon.TLB;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.Base.TLB.VarInteger;

/// <summary>
/// Represents a TON variable integer with N = 32.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<VarUInt32, NativeUInt256>))]
public class VarUInt32 :
    VarInt<VarUInt32, NativeUInt256>,
    IVarInt<VarUInt32, NativeUInt256>,
    IParsableTonInteger<VarUInt32, NativeUInt256>,
    IDeserializableTLBSchema<VarUInt32>
{
    static int IVarInt<VarUInt32, NativeUInt256>.N => 32;

    /// <inheritdoc/>
    public VarUInt32() { }

    /// <inheritdoc/>
    public VarUInt32(NativeUInt256 value) : base(value) { }

    /// <inheritdoc/>
    public VarUInt32(ref CellSlice slice) : base(ref slice) { }
    public static VarUInt32 Deserialize(ref CellSlice slice) => new(ref slice);
    public static implicit operator VarUInt32(NativeUInt256 value) => new(value);
    public static explicit operator NativeUInt256(VarUInt32 value) => value.Value;
}