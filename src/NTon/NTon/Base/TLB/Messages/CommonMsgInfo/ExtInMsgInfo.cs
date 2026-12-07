using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Is a case of external incoming message.
/// This means this type of messages sent from contracts to off-chain space.
/// Use case - wallet application request to wallet contract.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/data-formats/msg-tlb#ext_in_msg_info10"/>
[TLBSchema("ext_in_msg_info$10 " +
    "src:MsgAddressExt " +
    "dest:MsgAddressInt " +
    "import_fee:Grams " +
    "= CommonMsgInfo"
)]
public record ExtInMsgInfo : CommonMsgInfo
{
    /// <summary>
    /// Address of a external sender of the message.
    /// </summary>
    [JsonPropertyName("src")]
    public MsgAddressExt Source { get; init; } = MsgAddress.None;

    /// <summary>
    /// Address of smart contract destination of message.
    /// </summary>
    [JsonPropertyName("dest")]
    public required MsgAddressInt Destination { get; init; }

    /// <summary>
    /// Fee for executing and delivering of message.
    /// </summary>
    [JsonPropertyName("import_fee")]
    public Grams ImportFee { get; init; } = Grams.Zero;

    /// <inheritdoc/>
    public ExtInMsgInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    internal ExtInMsgInfo(ref CellSlice slice) : base(ref slice)
    {
        Source = slice.Load<MsgAddressExt>();
        Destination = slice.Load<MsgAddressInt>();
        ImportFee = new(ref slice);
    }
    public override int GetPayloadSize()
        => 2 + Source.GetPayloadSize() + Destination.GetPayloadSize() + ImportFee.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(0b10, 2); // ext_in_msg_info$10
        builder.StoreSchema(Source);
        builder.StoreSchema(Destination);
        builder.StoreSchema(ImportFee);
    }
}