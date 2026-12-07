using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.newBlockCandidateBroadcast " +
    "id:tonNode.blockIdExt " +
    "catchain_seqno:int " +
    "validator_set_hash:int " +
    "collator_signature:tonNode.blockSignature " +
    "data:bytes " +
    "= tonNode.Broadcast"
)]
public record NewBlockCandidateBroadcast : TLSchema<NewBlockCandidateBroadcast>, ITonNodeBroadcast
{
    [JsonPropertyName("id")]
    public required TonNodeBlockIdExt Id { get; init; }

    [JsonPropertyName("catchain_seqno")]
    public uint CatchainSeqNo { get; init; }

    [JsonPropertyName("validator_set_hash")]
    public uint ValidatorSetHash { get; init; }

    [JsonPropertyName("collator_signature")]
    public required BlockSignature CollatorSignature { get; init; }

    [JsonPropertyName("data")]
    public ByteArray Data { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public NewBlockCandidateBroadcast() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public NewBlockCandidateBroadcast(ref TLReader reader)
    {
        Id = new(ref reader);
        CatchainSeqNo = reader.ReadUInt32();
        ValidatorSetHash = reader.ReadUInt32();
        CollatorSignature = new(ref reader);
        Data = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            CollatorSignature.GetPayloadSize(false) +
            Data.GetPayloadSize(false) +
            8;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(CatchainSeqNo);
        writer.Write(ValidatorSetHash);
        writer.WriteSchema(CollatorSignature, false);
        writer.WriteSchema(Data, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new NewBlockCandidateBroadcast(ref reader);
}