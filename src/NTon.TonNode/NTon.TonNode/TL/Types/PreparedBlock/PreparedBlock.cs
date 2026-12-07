using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.prepared = tonNode.Prepared")]
public record PreparedBlock : TLSchema<PreparedBlock>, IPreparedBlock
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static PreparedBlock Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}