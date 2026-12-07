using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.fastSyncOverlayId " +
    "zero_state_file_hash:int256 " +
    "shard:tonNode.shardId " +
    "= tonNode.FastSyncOverlayId"
)]
public record FastSyncOverlayId : TLSchema<FastSyncOverlayId>, IDeserializableTLSchema
{
    [JsonPropertyName("zero_state_file_hash")]
    public Hash ZeroStateFileHash { get; init; } = Hash.Zero;

    [JsonPropertyName("shard")]
    public required ShardId Shard { get; init; }

    /// <inheritdoc/>
    public FastSyncOverlayId() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public FastSyncOverlayId(ref TLReader reader)
    {
        ZeroStateFileHash = new(ref reader);
        Shard = new(ref reader);
    }

    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            ZeroStateFileHash.GetPayloadSize(false) +
            Shard.GetPayloadSize(false);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(ZeroStateFileHash, false);
        writer.WriteSchema(Shard, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new FastSyncOverlayId(ref reader);
    public static PubOverlay CreatePublicKey(TonNodeBlockIdExt zeroState, ShardId shardId)
    {
        Span<byte> buffer = stackalloc byte[48];
        TLWriter writer = new(buffer);

        writer.Write(OpCode);
        writer.Write((int)shardId.Workchain);
        writer.Write(shardId.Shard);
        writer.WriteSchema(zeroState.FileHash, false);
        writer.EndWrite();

        return new() { Name = Hash.FromSha256Hash(buffer) };
    }
}