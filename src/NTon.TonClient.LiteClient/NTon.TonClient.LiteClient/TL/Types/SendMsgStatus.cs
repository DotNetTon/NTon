using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// A message sending status.
/// <para>Response to a <see cref="SendMessage">request</see> to send a message.</para>
/// </summary>
[TLSchema("liteServer.sendMsgStatus status:int = liteServer.SendMsgStatus")]
public record SendMsgStatus : TLSchema<SendMsgStatus>, ILiteServerResponse
{
    /// <summary>
    /// The sending status.
    /// </summary>
    public int Status { get; init; }

    /// <inheritdoc/>
    public SendMsgStatus() { }

    /// <inheritdoc/>
    public SendMsgStatus(ref TLReader reader) => Status = reader.ReadInt32();
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Status);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new SendMsgStatus(ref reader);
}