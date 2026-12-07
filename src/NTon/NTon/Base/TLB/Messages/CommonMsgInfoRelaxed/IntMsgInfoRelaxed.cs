using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.VarInteger;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Is a case of internal message.
/// This means they could be sent between contracts, and only between contracts.
/// Use case - ordinary cross contract messages.
/// </summary>
/// <seealso href="https://docs.ton.org/develop/smart-contracts/messages#message-layout"/>
[TLBSchema("int_msg_info$0 " +
    "ihr_disabled:Bool " +
    "bounce:Bool " +
    "bounced:Bool " +
    "src:MsgAddress " +
    "dest:MsgAddressInt " +
    "value:CurrencyCollection " +
    "extra_flags:(VarUInteger 16) " +
    "fwd_fee:Grams " +
    "created_lt:uint64 " +
    "created_at:uint32 " +
    "= CommonMsgInfoRelaxed"
)]
public record IntMsgInfoRelaxed : CommonMsgInfoRelaxed
{
    /// <summary>
    /// <see href="https://docs.ton.org/develop/blockchain/sharding-lifecycle#messages-and-instant-hypercube-routing-instant-hypercube-routing">Hyper cube routing</see> flag.
    /// </summary>
    [JsonPropertyName("ihr_disabled")]
    public bool IhrDisabled { get; init; }

    /// <summary>
    /// Message should be bounced if there are errors during processing.
    /// If message's flag bounce is <see cref="bool">true</see>, it calls bounceable.
    /// </summary>
    [JsonPropertyName("bounce")]
    public bool Bounce { get; init; }

    /// <summary>
    /// Flag that describes, that message itself is a result of bounce.
    /// </summary>
    [JsonPropertyName("bounced")]
    public bool Bounced { get; init; }

    /// <summary>
    /// Address of smart contract destination of message.
    /// </summary>
    [JsonPropertyName("dest")]
    public required MsgAddressInt Destination { get; init; }

    /// <summary>
    /// Structure which describes currency information including total funds transferred in message.
    /// </summary>
    [JsonPropertyName("value")]
    public CurrencyCollection Value { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("extra_flags")]
    public VarUInt16 ExtraFlags { get; init; } = VarUInt16.Zero;

    /// <summary>
    /// Fees for forwarding messages assigned by validators
    /// </summary>
    [JsonPropertyName("fwd_fee")]
    public Grams FwdFee { get; init; } = Grams.Zero;

    /// <inheritdoc/>
    public IntMsgInfoRelaxed() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public IntMsgInfoRelaxed(ref CellSlice slice) : base(ref slice)
    {
        IhrDisabled = slice.LoadBit();
        Bounce = slice.LoadBit();
        Bounced = slice.LoadBit();
        Source = slice.Load<MsgAddress>();
        Destination = slice.Load<MsgAddressInt>();
        Value = new(ref slice);
        ExtraFlags = new(ref slice);
        FwdFee = new(ref slice);
        CreatedLt = slice.LoadUInt64();
        CreatedAt = slice.LoadUInt32();
    }
    public override int GetPayloadSize() =>
        base.GetPayloadSize() +
        4 +
        Destination.GetPayloadSize() +
        Value.GetPayloadSize() + 
        ExtraFlags.GetPayloadSize() +
        FwdFee.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreBit(false); // int_msg_info$0
        builder.StoreBit(IhrDisabled);
        builder.StoreBit(Bounce);
        builder.StoreBit(Bounced);
        builder.StoreSchema(Source);
        builder.StoreSchema(Destination);
        builder.StoreSchema(Value);
        builder.StoreSchema(ExtraFlags);
        builder.StoreSchema(FwdFee);
        builder.StoreUInt64(CreatedLt);
        builder.StoreUInt32(CreatedAt);
    }
}