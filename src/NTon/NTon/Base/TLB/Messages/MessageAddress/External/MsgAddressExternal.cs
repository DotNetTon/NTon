using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// For example, a special external service may inspect the destination address
/// of all outbound external messages found in all blocks of the blockchain, and,
/// if a special magic number is present in the external_address field,
/// parse the remainder as an IP address and UDP port or a (TON Network) ADNL address,
/// and send a datagram with a copy of the message to the network address thus obtained.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/addresses/overview#external-addresses"/>
[TLBSchema("addr_extern$01 len:(## 9) external_address:(bits len) = MsgAddressExt")]
public record MsgAddressExternal : MsgAddressExt, IDeserializableTLBSchema<MsgAddressExternal>
{
    /// <summary>
    /// The maximum length of an <see cref="Address"/>.
    /// </summary>
    public const int MaxLength = 511; // the max value of nine bits

    /// <summary>
    /// The length in bits of the <see cref="AddressLength"/> property.
    /// </summary>
    private const int LengthBitsCount = 9;
    internal const byte OpCode = 0b01;

    /// <summary>
    /// The length of the <see cref="Address"/>.
    /// </summary>
    [JsonPropertyName("len")]
    public int AddressLength
    {
        get;
        init
        {
            if (value is < 0 or > MaxLength)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(AddressLength),
                    value,
                    $"Should be between 0 and {MaxLength}."
                );
            }

            field = value;
        }
    }

    /// <summary>
    /// The external address - any bytes, for example, an IP address with a port number.
    /// </summary>
    [JsonPropertyName("external_address")]
    public ByteArray Address { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public MsgAddressExternal() { }

    /// <inheritdoc/>
    internal MsgAddressExternal(ref CellSlice slice) : base(ref slice)
    {
        AddressLength = slice.LoadUInt16(LengthBitsCount);

        if (AddressLength > 0)
            Address = new(slice.LoadBitsAsBytes(AddressLength));
    }
    public override int GetPayloadSize() => 2 + LengthBitsCount + AddressLength;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2); // addr_extern$01
        builder.StoreInt32(AddressLength, LengthBitsCount);

        if (AddressLength > 0)
            builder.StoreBytes(Address.Span, AddressLength);
    }
    public new static MsgAddressExternal Deserialize(ref CellSlice slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(2), ref slice);

        return new MsgAddressExternal(ref slice);
    }
}