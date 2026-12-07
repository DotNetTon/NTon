using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.Consensus.TL;

[TLSchema("consensus.simplex.finalizeVote id:consensus.CandidateId = consensus.simplex.UnsignedVote")]
public record FinalizeVote : TLSchema<FinalizeVote>, IUnsignedVote
{
    [JsonPropertyName("id")]
    public required CandidateId Id { get; init; }

    /// <inheritdoc/>
    public FinalizeVote() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public FinalizeVote(ref TLReader reader) => Id = reader.ReadSchema<CandidateId>();
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(true);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new FinalizeVote(ref reader);
}