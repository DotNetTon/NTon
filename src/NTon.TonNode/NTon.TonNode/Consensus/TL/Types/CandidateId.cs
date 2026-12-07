using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.Consensus.TL;

[TLSchema("consensus.candidateId slot:int hash:int256 = consensus.CandidateId")]
public record CandidateId : TLSchema<CandidateId>, IDeserializableTLSchema
{
    [JsonPropertyName("slot")]
    public int Slot { get; init; }

    [JsonPropertyName("hash")]
    public Hash Hash { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public CandidateId() { }

    /// <inheritdoc/>
    public CandidateId(ref TLReader reader)
    {
        Slot = reader.ReadInt32();
        Hash = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Hash.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Slot);
        writer.WriteSchema(Hash, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new CandidateId(ref reader);
}