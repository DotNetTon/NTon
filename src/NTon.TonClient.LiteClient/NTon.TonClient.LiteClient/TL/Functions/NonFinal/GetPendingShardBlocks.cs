using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

[TLSchema("liteServer.nonfinal.getPendingShardBlocks " +
    "mode:# " +
    "wc:mode.0?int " +
    "shard:mode.0?long " +
    "= liteServer.nonfinal.PendingShardBlocks"
)]
public record GetPendingShardBlocks : TLSchema<GetPendingShardBlocks>, ILiteServerRequest<PendingShardBlocks>
{
    [JsonPropertyName("mode")]
    public PendingShardBlocksMode Mode { get; init; }

    [JsonPropertyName("wc")]
    public int? Workchain { get; init; }

    [JsonPropertyName("shard")]
    public ulong? Shard { get; init; }

    /// <inheritdoc/>
    public GetPendingShardBlocks() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public GetPendingShardBlocks(ref TLReader reader)
    {
        Mode = (PendingShardBlocksMode)reader.ReadUInt32();

        if ((Mode & PendingShardBlocksMode.ByShard) != 0)
        {
            Workchain = reader.ReadInt32();
            Shard = reader.ReadUInt64();
        }
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ((Mode & PendingShardBlocksMode.ByShard) != 0 ? 12 : 0) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);

        if ((Mode & PendingShardBlocksMode.ByShard) != 0)
        {
            if (!Workchain.HasValue)
                throw new TLWriterException($"Need to pass the parament {nameof(Workchain)}.", ref writer);

            if (!Shard.HasValue)
                throw new TLWriterException($"Need to pass the parament {nameof(Shard)}.", ref writer);

            writer.Write(Workchain.Value);
            writer.Write(Shard.Value);
        }
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new GetPendingShardBlocks(ref reader);
}