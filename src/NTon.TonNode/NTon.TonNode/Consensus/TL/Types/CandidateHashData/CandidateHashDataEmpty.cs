using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonNode.Consensus.TL;

[TLSchema("consensus.candidateHashDataEmpty " +
    "block:tonNode.blockIdExt " +
    "parent:consensus.candidateId " +
    "= consensus.CandidateHashData"
)]
public record CandidateHashDataEmpty : TLSchema<CandidateHashDataEmpty>, ICandidateHashData
{
    public required TonNodeBlockIdExt Block { get; init; }

    [JsonPropertyName("parent")]
    public required CandidateId Parent { get; init; }

    /// <inheritdoc/>
    public CandidateHashDataEmpty() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CandidateHashDataEmpty(ref TLReader reader)
    {
        Block = new(ref reader);
        Parent = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Block.GetPayloadSize(false) + Parent.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Block, false);
        writer.WriteSchema(Parent, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new CandidateHashDataEmpty(ref reader);
}