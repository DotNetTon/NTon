using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.notFound = tonNode.Prepared")]
public record NotFoundBlock : TLSchema<NotFoundBlock>, IPreparedBlock
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static NotFoundBlock Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}