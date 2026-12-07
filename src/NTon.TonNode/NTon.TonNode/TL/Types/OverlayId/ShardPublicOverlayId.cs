using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;
using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.shardPublicOverlayId " +
    "workchain:int " +
    "shard:long " +
    "zero_state_file_hash:int256 " +
    "= tonNode.ShardPublicOverlayId"
)]
public record ShardPublicOverlayId : TLSchema<ShardPublicOverlayId>, IDeserializableTLSchema
{
    [JsonPropertyName("workchain")]
    public Workchain Workchain { get; init; }

    [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.WriteAsString)]
    [JsonPropertyName("shard")]
    public long Shard { get; init; }

    [JsonPropertyName("zero_state_file_hash")]
    public Hash ZeroStateFileHash { get; init; } = Hash.Zero;

    private PubOverlay? _publicKey;

    /// <inheritdoc/>
    public ShardPublicOverlayId() { }

    /// <inheritdoc/>
    public ShardPublicOverlayId(IBlockIdExt zeroState)
    {
        Workchain = zeroState.Workchain;
        Shard = zeroState.Shard;
        ZeroStateFileHash = zeroState.FileHash;
    }

    /// <inheritdoc/>
    public ShardPublicOverlayId(ref TLReader reader)
    {
        Workchain = (Workchain)reader.ReadInt32();
        Shard = reader.ReadInt64();
        ZeroStateFileHash = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ZeroStateFileHash.GetPayloadSize(false) + 12;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((int)Workchain);
        writer.Write(Shard);
        writer.WriteSchema(ZeroStateFileHash, false);
    }
    public PubOverlay GetPublicKey() => _publicKey ??= new() { Name = GetHash() };
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new ShardPublicOverlayId(ref reader);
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