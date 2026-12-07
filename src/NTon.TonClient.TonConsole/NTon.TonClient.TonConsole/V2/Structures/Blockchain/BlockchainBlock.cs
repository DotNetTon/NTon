using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Config;
using NTon.Json;
using NTon.TonNode.TL;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/BlockchainBlock</remarks>
public readonly record struct BlockchainBlock : IBlockIdExt
{
    /// <inheritdoc cref="BlockInfo.AfterMerge"/>
    [JsonPropertyName("after_merge")]
    public bool AfterMerge { get; init; }

    /// <inheritdoc cref="BlockInfo.AfterSplit"/>
    [JsonPropertyName("after_split")]
    public bool AfterSplit { get; init; }

    /// <inheritdoc cref="BlockInfo.BeforeSplit"/>
    [JsonPropertyName("before_split")]
    public bool BeforeSplit { get; init; }

    /// <inheritdoc cref="BlockExtra.CreatedBy"/>
    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("created_by")]
    public Hash CreatedBy { get; init; }

    /// <inheritdoc cref="BlockInfo.EndLt"/>
    [JsonPropertyName("end_lt")]
    public ulong EndLt { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("file_hash")]
    public Hash FileHash { get; init; }

    /// <inheritdoc cref="BlockInfo.GenCatchainSeqNo"/>
    [JsonPropertyName("gen_catchain_seqno")]
    public uint GenCatchainSeqNo { get; init; }

    /// <inheritdoc cref="GlobalVersion.Capabilities"/>
    [JsonPropertyName("gen_software_capabilities")]
    public ulong? GenSoftwareCapabilities { get; init; }

    /// <inheritdoc cref="GlobalVersion.Version"/>
    [JsonPropertyName("gen_software_version")]
    public uint? GenSoftwareVersion { get; init; }

    /// <inheritdoc cref="BlockInfo.GenUTime"/>
    [JsonPropertyName("gen_utime")]
    public uint GenUTime { get; init; }

    /// <inheritdoc cref="Block.GlobalId"/>
    [JsonPropertyName("global_id")]
    public NetworkType GlobalId { get; init; }

    /// <inheritdoc cref="BlockExtra.InMsgDescriptor"/>
    [JsonPropertyName("in_msg_descr_length")]
    public int InMsgDescrLength { get; init; }

    /// <inheritdoc cref="BlockInfo.KeyBlock"/>
    [JsonPropertyName("key_block")]
    public bool KeyBlock { get; init; }

    /// <inheritdoc cref="BlockInfo.MasterRef"/>
    [JsonConverter(typeof(BlockIdConverter))]
    [JsonPropertyName("master_ref")]
    public TonNodeBlockId? MasterRef { get; init; }

    /// <inheritdoc cref="BlockInfo.MinRefMcSeqNo"/>
    [JsonPropertyName("min_ref_mc_seqno")]
    public uint MinRefMcSeqNo { get; init; }

    /// <inheritdoc cref="BlockExtra.OutMsgDescriptor"/>
    [JsonPropertyName("out_msg_descr_length")]
    public int OutMsgDescrLength { get; init; }

    /// <inheritdoc cref="BlockInfo.PrevKeyBlockSeqNo"/>
    [JsonPropertyName("prev_key_block_seqno")]
    public uint PrevKeyBlockSeqNo { get; init; }

    /// <inheritdoc cref="BlockInfo.PrevRef"/>
    [JsonConverter(typeof(BlockIdListConverter))]
    [JsonPropertyName("prev_refs")]
    public IReadOnlyList<TonNodeBlockId> PrevRefs { get; init; }

    /// <inheritdoc cref="BlockExtra.RandSeed"/>
    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("rand_seed")]
    public Hash RandSeed { get; init; }

    [BytesJsonConverter<Hash>(BytesEncoding.Hex)]
    [JsonPropertyName("root_hash")]
    public Hash RootHash { get; init; }

    [JsonPropertyName("seqno")]
    public uint SeqNo { get; init; }

    [JsonConverter(typeof(HexNumberJsonConverter<long>))]
    [JsonPropertyName("shard")]
    public long Shard { get; init; }

    /// <inheritdoc cref="BlockInfo.StartLt"/>
    [JsonPropertyName("start_lt")]
    public ulong StartLt { get; init; }

    [JsonPropertyName("tx_quantity")]
    public int TxQuantity { get; init; }

    /// <inheritdoc cref="BlockValueFlow"/>
    [JsonPropertyName("value_flow")]
    public BlockValueFlow ValueFlow { get; init; }

    /// <inheritdoc cref="BlockInfo.Version"/>
    [JsonPropertyName("version")]
    public int Version { get; init; }

    /// <inheritdoc cref="BlockInfo.VertSeqNo"/>
    [JsonPropertyName("vert_seqno")]
    public uint VertSeqNo { get; init; }

    /// <inheritdoc cref="BlockInfo.WantMerge"/>
    [JsonPropertyName("want_merge")]
    public bool WantMerge { get; init; }

    /// <inheritdoc cref="BlockInfo.WantSplit"/>
    [JsonPropertyName("want_split")]
    public bool WantSplit { get; init; }

    [JsonPropertyName("workchain_id")]
    public Workchain Workchain { get; init; }
}