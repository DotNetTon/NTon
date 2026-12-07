using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.currentTime now:int = liteServer.CurrentTime")]
public record CurrentTime : TLSchema<CurrentTime>, ILiteServerResponse
{
    public int Now { get; init; }

    /// <inheritdoc/>
    public CurrentTime() { }

    /// <inheritdoc/>
    public CurrentTime(ref TLReader reader) => Now = reader.ReadInt32();
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Now);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new CurrentTime(ref reader);
}