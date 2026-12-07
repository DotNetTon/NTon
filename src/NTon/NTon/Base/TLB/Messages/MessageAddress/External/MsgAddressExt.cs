using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// External addresses are closely related to <see href="https://docs.ton.org/foundations/messages/overview">External messages</see>:
/// ones that originate outside the blockchain or are intended for actors outside it.
/// These messages enable interaction between smart contracts and the external world.
/// </summary>
/// <remarks>
/// Actually, external addresses are ignored by the TON Blockchain software altogether,
/// but may be used by external software for its own purposes.
/// </remarks>
/// <seealso href="https://docs.ton.org/foundations/addresses/overview#external-addresses"/>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(MsgAddressExternal), "addr_extern")]
[JsonDerivedType(typeof(MsgAddressNone), "addr_none")]
[TLBSchema("_ _:MsgAddressExt = MsgAddress")]
public abstract record MsgAddressExt : MsgAddress, IDeserializableTLBSchema<MsgAddressExt>
{
    /// <inheritdoc/>
    internal MsgAddressExt() { }

    /// <inheritdoc/>
    internal MsgAddressExt(ref CellSlice slice) : base(ref slice) { }
    public new static MsgAddressExt Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8(2);

        return TryDeserialize(ref slice, opCode)
               ?? throw OpCodeTLBSchemaExtensions.OpCodeInvalidException([
                   MsgAddressExternal.OpCode,
                   MsgAddressNone.OpCode
               ], opCode, ref slice);
    }

    /// <inheritdoc cref="Deserialize(ref CellSlice)"/>
    /// <param name="opCode">The read opcode.</param>
    internal static MsgAddressExt? TryDeserialize(ref CellSlice slice, byte opCode)
    {
        return opCode switch
        {
            MsgAddressExternal.OpCode => new MsgAddressExternal(ref slice),
            MsgAddressNone.OpCode => None,
            _ => null
        };
    }
}