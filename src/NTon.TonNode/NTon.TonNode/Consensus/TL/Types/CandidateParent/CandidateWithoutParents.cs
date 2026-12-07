using NTon.TL;

namespace NTon.TonNode.Consensus.TL;

[TLSchema("consensus.candidateWithoutParents = consensus.CandidateParent")]
public record CandidateWithoutParents : TLSchema<CandidateWithoutParents>, ICandidateParent
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static CandidateWithoutParents Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}