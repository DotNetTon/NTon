using System.Diagnostics.CodeAnalysis;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.nonfinal.candidateInfo " +
    "id:liteServer.nonfinal.candidateId " +
    "available:Bool " +
    "approved_weight:long " +
    "signed_weight:long " +
    "total_weight:long " +
    "= liteServer.nonfinal.CandidateInfo"
)]
public record CandidateInfo : TLSchema<CandidateInfo>, IDeserializableTLSchema
{
    public required CandidateId Id { get; init; }
    public bool Available { get; init; }
    public long ApprovedWeight { get; init; }
    public long SignedWeight { get; init; }
    public long TotalWeight { get; init; }

    /// <inheritdoc/>
    public CandidateInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public CandidateInfo(ref TLReader reader)
    {
        Id = new(ref reader);
        Available = reader.ReadBool();
        ApprovedWeight = reader.ReadInt64();
        SignedWeight = reader.ReadInt64();
        TotalWeight = reader.ReadInt64();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false) + 28;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(Available);
        writer.Write(ApprovedWeight);
        writer.Write(SignedWeight);
        writer.Write(TotalWeight);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new CandidateInfo(ref reader);
}