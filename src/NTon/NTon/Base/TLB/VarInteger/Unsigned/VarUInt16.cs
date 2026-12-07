using System.Text.Json.Serialization;
using NTon.TLB;
using NativeUInt128 = System.UInt128;

namespace NTon.Base.TLB.VarInteger;

/// <summary>
/// Represents a TON variable integer with N = 16.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<VarUInt16, NativeUInt128>))]
public class VarUInt16 :
    VarInt<VarUInt16, NativeUInt128>,
    IVarInt<VarUInt16, NativeUInt128>,
    IParsableTonInteger<VarUInt16, NativeUInt128>,
    IDeserializableTLBSchema<VarUInt16>
{
    static int IVarInt<VarUInt16, NativeUInt128>.N => 16;

    /// <inheritdoc/>
    public VarUInt16() { }

    /// <inheritdoc/>
    public VarUInt16(NativeUInt128 value) : base(value) { }

    /// <inheritdoc/>
    public VarUInt16(ref CellSlice slice) : base(ref slice) { }
    public static VarUInt16 Deserialize(ref CellSlice slice) => new(ref slice);
    public static implicit operator VarUInt16(NativeUInt128 value) => new(value);
    public static explicit operator NativeUInt128(VarUInt16 value) => value.Value;
}