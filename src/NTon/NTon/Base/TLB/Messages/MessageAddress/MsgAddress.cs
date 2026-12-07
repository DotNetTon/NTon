using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Represents a scheme of various serialization for addresses.
/// Depends on which participant (on-chain or off-chain) messages sent, different structures using.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(MsgAddressStd), "addr_std")]
[JsonDerivedType(typeof(MsgAddressVar), "addr_var")]
[JsonDerivedType(typeof(MsgAddressExternal), "addr_extern")]
[JsonDerivedType(typeof(MsgAddressNone), "addr_none")]
public abstract record MsgAddress : TLBSchema, IDeserializableTLBSchema<MsgAddress>
{
    /// <inheritdoc cref="MsgAddressNone"/>
    public static MsgAddressNone None => MsgAddressNone.Instance;

    /// <inheritdoc/>
    internal MsgAddress() { }

    /// <inheritdoc/>
    internal MsgAddress(ref CellSlice slice) : base(ref slice) { }
    public static MsgAddress Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8(2);

        MsgAddress? msgAddressInt = MsgAddressInt.TryDeserialize(ref slice, opCode);
        MsgAddress? msgAddressExt = MsgAddressExt.TryDeserialize(ref slice, opCode);

        return (msgAddressInt ?? msgAddressExt)!;
    }
}