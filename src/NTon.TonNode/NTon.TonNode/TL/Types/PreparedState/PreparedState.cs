using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.preparedState = tonNode.PreparedState")]
public record PreparedState : TLSchema<PreparedState>, IPreparedState
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static PreparedState Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}