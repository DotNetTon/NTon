using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.newBlockCandidateBroadcastCompressedV2 " +
    "id:tonNode.blockIdExt " +
    "catchain_seqno:int " +
    "validator_set_hash:int " +
    "collator_signature:tonNode.blockSignature " +
    "flags:# " +
    "compressed:bytes " +
    "= tonNode.Broadcast"
)]
public record NewBlockCandidateBroadcastCompressedV2 :
    TLSchema<NewBlockCandidateBroadcastCompressedV2>,
    ITonNodeBroadcast
{
    [JsonPropertyName("id")]
    public required TonNodeBlockIdExt Id { get; init; }

    [JsonPropertyName("catchain_seqno")]
    public uint CatchainSeqNo { get; init; }

    [JsonPropertyName("validator_set_hash")]
    public uint ValidatorSetHash { get; init; }

    [JsonPropertyName("collator_signature")]
    public required BlockSignature CollatorSignature { get; init; }

    [JsonPropertyName("flags")]
    public uint Flags { get; init; }

    [JsonPropertyName("compressed")]
    public ByteArray Compressed { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public NewBlockCandidateBroadcastCompressedV2() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public NewBlockCandidateBroadcastCompressedV2(ref TLReader reader)
    {
        Id = new(ref reader);
        CatchainSeqNo = reader.ReadUInt32();
        ValidatorSetHash = reader.ReadUInt32();
        CollatorSignature = new(ref reader);
        Flags = reader.ReadUInt32();
        Compressed = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(false) +
            CollatorSignature.GetPayloadSize(false) +
            Compressed.GetPayloadSize(false) +
            12;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(CatchainSeqNo);
        writer.Write(ValidatorSetHash);
        writer.WriteSchema(CollatorSignature, false);
        writer.Write(Flags);
        writer.WriteSchema(Compressed, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
        => new NewBlockCandidateBroadcastCompressedV2(ref reader);
}