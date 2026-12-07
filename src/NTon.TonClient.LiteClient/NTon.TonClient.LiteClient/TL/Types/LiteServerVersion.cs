using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.version mode:# version:int capabilities:long now:int = liteServer.Version")]
public record LiteServerVersion : TLSchema<LiteServerVersion>, ILiteServerResponse
{
    public uint Mode { get; init; }
    public int Version { get; init; }
    public long Capabilities { get; init; }
    public int Now { get; init; }

    /// <inheritdoc/>
    public LiteServerVersion() { }

    /// <inheritdoc/>
    public LiteServerVersion(ref TLReader reader)
    {
        Mode = reader.ReadUInt32();
        Version = reader.ReadInt32();
        Capabilities = reader.ReadInt64();
        Now = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 20;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Mode);
        writer.Write(Version);
        writer.Write(Capabilities);
        writer.Write(Now);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new LiteServerVersion(ref reader);
}