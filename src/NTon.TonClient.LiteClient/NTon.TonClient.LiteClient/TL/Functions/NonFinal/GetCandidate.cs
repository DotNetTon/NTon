using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.nonfinal.getCandidate " +
    "id:liteServer.nonfinal.candidateId " +
    "= liteServer.nonfinal.Candidate"
)]
public record GetCandidate : TLSchema<GetCandidate>, ILiteServerRequest<Candidate>
{
    public required CandidateId Id { get; init; }

    /// <inheritdoc/>
    public GetCandidate() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetCandidate(ref TLReader reader) => Id = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetCandidate(ref reader);
}