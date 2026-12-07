using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Is a case of external outgoing message.
/// This means they could be sent from contracts to off-chain space.
/// Use case - logs.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/msg-tlb#ext_out_msg_info11"/>
[TLBSchema("ext_out_msg_info$11 " +
    "src:MsgAddressInt " +
    "dest:MsgAddressExt " +
    "created_lt:uint64 " +
    "created_at:uint32 " +
    "= CommonMsgInfo"
)]
public record ExtOutMsgInfo : CommonMsgInfo
{
    /// <summary>
    /// Address of a external sender of the message.
    /// </summary>
    [JsonPropertyName("src")]
    public required MsgAddressInt Source { get; init; }

    /// <summary>
    /// General structure using in TON for initializing new contracts.
    /// </summary>
    [JsonPropertyName("dest")]
    public MsgAddressExt Destination { get; init; } = MsgAddress.None;

    /// <summary>
    /// Logic time of sending message assigned by validator.
    /// Using for ordering actions in smart contract.
    /// </summary>
    /// <seealso href="https://docs.ton.org/develop/smart-contracts/guidelines/message-delivery-guarantees#what-is-a-logical-time"/>
    [JsonPropertyName("created_lt")]
    public ulong CreatedLt { get; init; }

    /// <summary>
    /// Unix timestamp.
    /// </summary>
    [JsonPropertyName("created_at")]
    public uint CreatedAt { get; init; }

    /// <inheritdoc/>
    public ExtOutMsgInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal ExtOutMsgInfo(ref CellSlice slice) : base(ref slice)
    {
        Source = slice.Load<MsgAddressInt>();
        Destination = slice.Load<MsgAddressExt>();
        CreatedLt = slice.LoadUInt64();
        CreatedAt = slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 98 + Source.GetPayloadSize() + Destination.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(0b11, 2); // ext_out_msg_info$11
        builder.StoreSchema(Source);
        builder.StoreSchema(Destination);
        builder.StoreUInt64(CreatedLt);
        builder.StoreUInt32(CreatedAt);
    }
}