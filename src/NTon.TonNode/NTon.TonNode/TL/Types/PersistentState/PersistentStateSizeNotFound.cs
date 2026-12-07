using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.persistentStateSizeNotFound = tonNode.PersistentStateSize")]
public record PersistentStateSizeNotFound : TLSchema<PersistentStateSizeNotFound>, IPersistentStateSize
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static PersistentStateSizeNotFound Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}