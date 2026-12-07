using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.Consensus.TL;

[TLSchema("consensus.simplex.notarizeVote id:consensus.CandidateId = consensus.simplex.UnsignedVote")]
public record NotarizeVote : TLSchema<NotarizeVote>, IUnsignedVote
{
    [JsonPropertyName("id")]
    public required CandidateId Id { get; init; }

    /// <inheritdoc/>
    public NotarizeVote() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public NotarizeVote(ref TLReader reader) => Id = reader.ReadSchema<CandidateId>();
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(true);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, true);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new NotarizeVote(ref reader);
}