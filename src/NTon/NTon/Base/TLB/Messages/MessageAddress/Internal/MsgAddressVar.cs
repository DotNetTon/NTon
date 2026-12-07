using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Represents addresses in workchains with a large 32-bit workchain_id, or addresses with a length not equal to 256.
/// Currently, it is not used and is intended for future extensions.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/addresses/overview#internal-addresses"/>
[TLBSchema("addr_var$11 " +
    "anycast:(Maybe Anycast) " +
    "addr_len:(## 9) " +
    "workchain_id:int32 " +
    "address:(bits addr_len) " +
    "= MsgAddressInt"
)]
public record MsgAddressVar : MsgAddressInt, IDeserializableTLBSchema<MsgAddressVar>
{
    /// <summary>
    /// The maximum length of an <see cref="Address"/>.
    /// </summary>
    public const int MaxLength = 511; // the max value of nine bits

    /// <summary>
    /// The length in bits of the <see cref="AddressLength"/> property.
    /// </summary>
    private const int LengthBitsCount = 9;
    internal const byte OpCode = 0b11;

    /// <summary>
    /// The length of the <see cref="Address"/>.
    /// </summary>
    [JsonPropertyName("addr_len")]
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
    /// This field is usually called account_id or a hash part of an address.
    /// </summary>
    [JsonPropertyName("address")]
    public ByteArray Address { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public MsgAddressVar() { }

    /// <inheritdoc/>
    internal MsgAddressVar(ref CellSlice slice)
    {
        Anycast = slice.LoadMaybe<Anycast>();
        AddressLength = slice.LoadUInt16(LengthBitsCount);
        Workchain = (Workchain)slice.LoadInt32();

        if (AddressLength > 0)
            Address = new(slice.LoadBitsAsBytes(AddressLength));
    }
    public override int GetPayloadSize() => 35 + LengthBitsCount + (Anycast?.GetPayloadSize() ?? 0) + AddressLength;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2); // addr_var$11
        builder.StoreMaybe(Anycast);
        builder.StoreInt32(AddressLength, LengthBitsCount);
        builder.StoreInt32((int)Workchain);

        if (AddressLength > 0)
            builder.StoreBytes(Address.Span, AddressLength);
    }
    public new static MsgAddressVar Deserialize(ref CellSlice slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(2), ref slice);

        return new MsgAddressVar(ref slice);
    }
}