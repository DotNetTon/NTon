using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Is a case of external outgoing message.
/// This means they could be sent from contracts to off-chain space.
/// Use case - logs.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/smart-contracts/messages#message-layout"/>
[TLBSchema("ext_out_msg_info$11 " +
    "src:MsgAddress " +
    "dest:MsgAddressExt " +
    "created_lt:uint64 " +
    "created_at:uint32 " +
    "= CommonMsgInfoRelaxed"
)]
public record ExtOutMsgInfoRelaxed : CommonMsgInfoRelaxed
{
    /// <summary>
    /// General structure using in TON for initializing new contracts.
    /// </summary>
    [JsonPropertyName("dest")]
    public MsgAddressExt Destination { get; init; } = MsgAddress.None;

    /// <inheritdoc/>
    public ExtOutMsgInfoRelaxed() { }

    /// <inheritdoc/>
    public ExtOutMsgInfoRelaxed(ref CellSlice slice) : base(ref slice)
    {
        Source = slice.Load<MsgAddress>();
        Destination = slice.Load<MsgAddressExt>();
        CreatedLt = slice.LoadUInt64();
        CreatedAt = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => base.GetPayloadSize() + 2 + Destination.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(0b11, 2); // ext_out_msg_info$11
        builder.StoreSchema(Source);
        builder.StoreSchema(Destination);
        builder.StoreUInt64(CreatedLt);
        builder.StoreUInt32(CreatedAt);
    }
}