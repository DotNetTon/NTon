using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.notFoundState = tonNode.PreparedState")]
public record NotFoundState : TLSchema<NotFoundState>, IPreparedState
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static NotFoundState Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}