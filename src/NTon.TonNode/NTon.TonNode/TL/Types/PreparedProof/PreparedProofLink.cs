using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.preparedProofLink = tonNode.PreparedProof")]
public record PreparedProofLink : TLSchema<PreparedProofLink>, IPreparedProof
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static PreparedProofLink Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}