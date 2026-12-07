using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.outMsgQueueProofEmpty = tonNode.OutMsgQueueProof")]
public record OutMsgQueueProofEmpty : TLSchema<OutMsgQueueProofEmpty>, IOutMsgQueueProof
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static OutMsgQueueProofEmpty Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}