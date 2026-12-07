using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.nonfinal.candidate " +
    "id:liteServer.nonfinal.candidateId " +
    "data:bytes " +
    "collated_data:bytes " +
    "= liteServer.nonfinal.Candidate"
)]
public record Candidate : TLSchema<Candidate>, ILiteServerResponse
{
    public required CandidateId Id { get; init; }
    public ByteArray Data { get; init; } = ByteArray.Empty;
    public ByteArray CollatedData { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public Candidate() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public Candidate(ref TLReader reader)
    {
        Id = new(ref reader);
        Data = new(ref reader);
        CollatedData = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            Data.GetPayloadSize(false) +
            CollatedData.GetPayloadSize(false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.WriteSchema(Data, false);
        writer.WriteSchema(CollatedData, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new Candidate(ref reader);
}