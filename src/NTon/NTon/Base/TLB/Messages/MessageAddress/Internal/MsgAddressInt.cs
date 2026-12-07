using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Represents an on-chain participant address.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/addresses/overview#internal-addresses"/>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(MsgAddressStd), "addr_std")]
[JsonDerivedType(typeof(MsgAddressVar), "addr_var")]
[TLBSchema("_ _:MsgAddressInt = MsgAddress")]
public abstract record MsgAddressInt : MsgAddress, IDeserializableTLBSchema<MsgAddressInt>
{
    /// <summary>
    /// Additional address data, currently do not used in ordinary internal messages.
    /// </summary>
    [JsonPropertyName("anycast")]
    public Anycast? Anycast { get; init; }

    [JsonPropertyName("workchain_id")]
    public Workchain Workchain { get; init; }

    /// <inheritdoc/>
    internal MsgAddressInt() { }

    /// <inheritdoc/>
    internal MsgAddressInt(ref CellSlice slice) : base(ref slice) { }
    public new static MsgAddressInt Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8(2);

        return TryDeserialize(ref slice, opCode)
               ?? throw OpCodeTLBSchemaExtensions.OpCodeInvalidException([
                   MsgAddressStd.OpCode,
                   MsgAddressVar.OpCode
               ], opCode, ref slice);
    }

    /// <inheritdoc cref="Deserialize(ref CellSlice)"/>
    /// <param name="opCode">The read opcode.</param>
    internal static MsgAddressInt? TryDeserialize(ref CellSlice slice, byte opCode)
    {
        return opCode switch
        {
            MsgAddressStd.OpCode => new MsgAddressStd(ref slice),
            MsgAddressVar.OpCode => new MsgAddressVar(ref slice),
            _ => null
        };
    }
}