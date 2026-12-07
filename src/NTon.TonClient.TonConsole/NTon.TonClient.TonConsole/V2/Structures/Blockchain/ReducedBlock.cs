using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.Json;
using NTon.TonNode.TL;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/ReducedBlock</remarks>
public readonly record struct ReducedBlock : IBlockId
{
    /// <inheritdoc cref="BlockInfo.MasterRef"/>
    [JsonConverter(typeof(BlockIdConverter))]
    [JsonPropertyName("master_ref")]
    public TonNodeBlockId? MasterRef { get; init; }

    [JsonConverter(typeof(BlockIdListConverter))]
    [JsonPropertyName("parent")]
    public IReadOnlyList<TonNodeBlockId> Parent { get; init; }

    [JsonPropertyName("seqno")]
    public uint SeqNo { get; init; }

    [JsonConverter(typeof(HexNumberJsonConverter<long>))]
    [JsonPropertyName("shard")]
    public long Shard { get; init; }

    [JsonConverter(typeof(BlockIdListConverter))]
    [JsonPropertyName("shards_blocks")]
    public IReadOnlyList<TonNodeBlockId> ShardsBlocks { get; init; }

    [JsonPropertyName("tx_quantity")]
    public int TxQuantity { get; init; }

    /// <inheritdoc cref="BlockInfo.GenUTime"/>
    [JsonPropertyName("utime")]
    public uint UTime { get; init; }

    [JsonPropertyName("workchain_id")]
    public Workchain Workchain { get; init; }
}