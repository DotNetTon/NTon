using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.Consensus.TL;

[TLSchema("consensus.simplex.skipVote slot:int = consensus.simplex.UnsignedVote")]
public record SkipVote : TLSchema<SkipVote>, IUnsignedVote
{
    [JsonPropertyName("slot")]
    public int Slot { get; init; }

    /// <inheritdoc/>
    public SkipVote() { }

    /// <inheritdoc/>
    public SkipVote(ref TLReader reader) => Slot = reader.ReadInt32();
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Slot);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new SkipVote(ref reader);
}