using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Standardized addresses with a fixed length that are suitable for SHA256 encryption.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/addresses/overview#internal-addresses"/>
[TLBSchema("addr_std$10 anycast:(Maybe Anycast) workchain_id:int8 address:bits256 = MsgAddressInt")]
public record MsgAddressStd : MsgAddressInt, IAddress, IDeserializableTLBSchema<MsgAddressStd>
{
    internal const byte OpCode = 0b10;

    [JsonPropertyName("address")]
    public Hash Address { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public MsgAddressStd() { }

    /// <inheritdoc cref="Address.Address(IAddress)"/>
    public MsgAddressStd(IAddress address)
    {
        Workchain = address.Workchain;
        Address = address.Address;
    }
    public bool AddressEquals(IAddress? other)
        => other is not null && other.Workchain == Workchain && other.Address.Equals(Address);

    /// <inheritdoc/>
    internal MsgAddressStd(ref CellSlice slice)
    {
        Anycast = slice.LoadMaybe<Anycast>();
        Workchain = (Workchain)slice.LoadInt8();
        Address = new(ref slice);
    }
    public override int GetPayloadSize() => 267 + (Anycast?.GetPayloadSize() ?? 0);
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2); // addr_std$10
        builder.StoreMaybe(Anycast);
        builder.StoreInt8((sbyte)Workchain);
        builder.StoreSchema(Address);
    }
    public new static MsgAddressStd Deserialize(ref CellSlice slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(2), ref slice);

        return new MsgAddressStd(ref slice);
    }
}