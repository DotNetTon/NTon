using NTon.TL;

namespace NTon.TonClient.LiteClient.TL.Types;

[TLSchema("liteServer.debug.verbosity value:int = liteServer.debug.Verbosity")]
public record DebugVerbosity : TLSchema<DebugVerbosity>, ILiteServerResponse
{
    public int Value { get; init; }

    /// <inheritdoc/>
    public DebugVerbosity() { }

    /// <inheritdoc/>
    public DebugVerbosity(ref TLReader reader) => Value = reader.ReadInt32();
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Value);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DebugVerbosity(ref reader);
}