using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.preparedProof = tonNode.PreparedProof")]
public record PreparedProof : TLSchema<PreparedProof>, IPreparedProof
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static PreparedProof Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}