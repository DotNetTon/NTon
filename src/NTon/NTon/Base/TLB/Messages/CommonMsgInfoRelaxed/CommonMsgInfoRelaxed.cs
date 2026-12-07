using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;
using NTon.Utils;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Represents a list of parameters, that defines how <see cref="MessageRelaxed"/> will be delivered in TON blockchain.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(IntMsgInfoRelaxed), "int_msg_info")]
[JsonDerivedType(typeof(ExtOutMsgInfoRelaxed), "ext_out_msg_info")]
public abstract record CommonMsgInfoRelaxed : TLBSchema, IMessageInfo<CommonMsgInfoRelaxed>
{
    /// <summary>
    /// Address of smart contract sender of message.
    /// </summary>
    [JsonPropertyName("src")]
    public MsgAddress Source { get; init; } = MsgAddress.None;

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
    internal CommonMsgInfoRelaxed() { }

    /// <inheritdoc/>
    internal CommonMsgInfoRelaxed(ref CellSlice slice) : base(ref slice) { }
    public override int GetPayloadSize() => Source.GetPayloadSize() + 96;
    public static CommonMsgInfoRelaxed Deserialize(ref CellSlice slice)
    {
        bool flag1 = slice.LoadBit();

        if (!flag1)
            return new IntMsgInfoRelaxed(ref slice);

        bool flag2 = slice.LoadBit();

        if (flag2)
            return new ExtOutMsgInfoRelaxed(ref slice);

        throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
            [0b0, 0b11],
            (uint)((flag1.ToInt() << 1) + flag2.ToInt()),
            ref slice
        );
    }
}