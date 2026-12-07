using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// It is used as a stub for the source or destination field in incoming and outgoing external messages
/// when there is no need to put any explanatory information for off-chain actors.
/// It is also used as a stub for the source address of internal messages,
/// since this field is always overwritten to the correct one by the validators.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/addresses/overview#external-addresses"/>
[TLBSchema("addr_none$00 = MsgAddressExt")]
public record MsgAddressNone : MsgAddressExt, IDeserializableTLBSchema<MsgAddressNone>
{
    internal const byte OpCode = 0b00;

    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static MsgAddressNone Instance { get; } = new();

    /// <inheritdoc/>
    public MsgAddressNone() { }
    public override int GetPayloadSize() => 2;
    public override void Serialize(ref CellBuilder builder) => builder.StoreUInt8(OpCode, 2); // addr_none$00
    public new static MsgAddressNone Deserialize(ref CellSlice slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(2), ref slice);

        return Instance;
    }
}