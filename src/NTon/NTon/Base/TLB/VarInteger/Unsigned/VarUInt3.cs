using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.VarInteger;

/// <summary>
/// Represents a TON variable integer with N = 3.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<VarUInt3, ushort>))]
public class VarUInt3 :
    VarInt<VarUInt3, ushort>,
    IVarInt<VarUInt3, ushort>,
    IParsableTonInteger<VarUInt3, ushort>,
    IDeserializableTLBSchema<VarUInt3>
{
    static int IVarInt<VarUInt3, ushort>.N => 3;

    /// <inheritdoc/>
    public VarUInt3() { }

    /// <inheritdoc/>
    public VarUInt3(ushort value) : base(value) { }

    /// <inheritdoc/>
    public VarUInt3(ref CellSlice slice) : base(ref slice) { }
    public static VarUInt3 Deserialize(ref CellSlice slice) => new(ref slice);
    public static implicit operator VarUInt3(ushort value) => new(value);
    public static explicit operator ushort(VarUInt3 value) => value.Value;
}