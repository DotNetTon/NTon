using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Messages;
using NTon.TL;
using NTon.TL.Lazy;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// The send message request.
/// </summary>
[TLSchema("liteServer.sendMessage body:bytes = liteServer.SendMsgStatus")]
public record SendMessage : TLSchema<SendMessage>, ILiteServerRequest<SendMsgStatus>
{
    /// <summary>
    /// Message being sent.
    /// </summary>
    public required LazyTLBSchema<Message> Message { get; init; }

    /// <inheritdoc/>
    public SendMessage() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public SendMessage(ref TLReader reader) => Message = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Message.PayloadSize;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        Message.Serialize(ref writer);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new SendMessage(ref reader);
}