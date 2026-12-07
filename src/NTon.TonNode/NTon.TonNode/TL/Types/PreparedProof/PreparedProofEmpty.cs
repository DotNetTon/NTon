using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.preparedProofEmpty = tonNode.PreparedProof")]
public record PreparedProofEmpty : TLSchema<PreparedProofEmpty>, IPreparedProof
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static PreparedProofEmpty Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}