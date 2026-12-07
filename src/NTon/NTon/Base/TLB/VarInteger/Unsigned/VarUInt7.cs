using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.VarInteger;

/// <summary>
/// Represents a TON variable integer with N = 7.
/// </summary>
[JsonConverter(typeof(TonIntegerJsonConverter<VarUInt7, ulong>))]
public class VarUInt7 :
    VarInt<VarUInt7, ulong>,
    IVarInt<VarUInt7, ulong>,
    IParsableTonInteger<VarUInt7, ulong>,
    IDeserializableTLBSchema<VarUInt7>
{
    static int IVarInt<VarUInt7, ulong>.N => 7;

    /// <inheritdoc/>
    public VarUInt7() { }

    /// <inheritdoc/>
    public VarUInt7(ulong value) : base(value) { }

    /// <inheritdoc/>
    public VarUInt7(ref CellSlice slice) : base(ref slice) { }
    public static VarUInt7 Deserialize(ref CellSlice slice) => new(ref slice);
    public static implicit operator VarUInt7(ulong value) => new(value);
    public static explicit operator ulong(VarUInt7 value) => value.Value;
}