using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonNode.Consensus.TL;

[TLSchema("consensus.candidateHashDataOrdinary " +
    "block:tonNode.blockIdExt " +
    "collated_file_hash:int256 " +
    "parent:consensus.CandidateParent " +
    "= consensus.CandidateHashData"
)]
public record CandidateHashDataOrdinary : TLSchema<CandidateHashDataOrdinary>, ICandidateHashData
{
    public required TonNodeBlockIdExt Block { get; init; }

    [JsonPropertyName("collated_file_hash")]
    public Hash CollatedFileHash { get; init; } = Hash.Zero;

    [JsonPropertyName("parent")]
    public required ICandidateParent Parent { get; init; }

    /// <inheritdoc/>
    public CandidateHashDataOrdinary() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CandidateHashDataOrdinary(ref TLReader reader)
    {
        Block = new(ref reader);
        CollatedFileHash = new(ref reader);
        Parent = reader.ReadSchema<ICandidateParent>();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Block.GetPayloadSize(false) +
            CollatedFileHash.GetPayloadSize(false) +
            Parent.GetPayloadSize(true);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Block, false);
        writer.WriteSchema(CollatedFileHash, false);
        writer.WriteSchema(Parent, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new CandidateHashDataOrdinary(ref reader);
}