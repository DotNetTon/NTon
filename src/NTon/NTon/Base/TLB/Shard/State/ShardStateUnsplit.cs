using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.MessageQueue;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Shard;

/// <summary>
/// The structure containing either information about the shard.
/// </summary>
/// <seealso href="https://docs.ton.org/v3/documentation/data-formats/tlb/block-layout#shardstate-unsplitted"/>
[TLBSchema(0x9023AFE2, "shard_state#9023afe2 " +
    "global_id:int32 " +
    "shard_id:ShardIdent " +
    "seq_no:uint32 " +
    "vert_seq_no:# " +
    "gen_utime:uint32 " +
    "gen_lt:uint64 " +
    "min_ref_mc_seqno:uint32 " +
    "out_msg_queue_info:^OutMsgQueueInfo " +
    "before_split:(## 1) " +
    "accounts:^ShardAccounts " +
    "^[ " +
    "overload_history:uint64 " +
    "underload_history:uint64 " +
    "total_balance:CurrencyCollection " +
    "total_validator_fees:CurrencyCollection " +
    "libraries:(HashmapE 256 LibDescr) " +
    "master_ref:(Maybe BlkMasterInfo) " +
    "] " +
    "custom:(Maybe ^McStateExtra) " +
    "= ShardStateUnsplit"
)]
public record ShardStateUnsplit :
    OpCodeTLBSchema<ShardStateUnsplit>,
    IDeserializableTLBSchema<ShardStateUnsplit>,
    IShardState
{
    /// <summary>
    /// An ID of the network where this block is created.
    /// <para>-239 for mainnet and -3 for testnet.</para>
    /// </summary>
    [JsonPropertyName("global_id")]
    public NetworkType GlobalId { get; init; }

    /// <inheritdoc cref="ShardIdent"/>
    [JsonPropertyName("shard_id")]
    public required ShardIdent ShardId { get; init; }

    /// <summary>
    /// The latest sequence number associated with this shardchain.
    /// </summary>
    [JsonPropertyName("seq_no")]
    public uint SeqNo { get; init; }

    /// <summary>
    /// The latest vertical sequence number associated with this shardchain.
    /// </summary>
    [JsonPropertyName("vert_seq_no")]
    public uint VertSeqNo { get; init; }

    /// <summary>
    /// The generation time associated with the creation of the shard.
    /// </summary>
    [JsonPropertyName("gen_utime")]
    public uint GenUtime { get; init; }

    /// <summary>
    /// The logical time associated with the creation of the shard.
    /// </summary>
    [JsonPropertyName("gen_lt")]
    public ulong GenLt { get; init; }

    /// <summary>
    /// Sequence number of the latest referenced masterchain block.
    /// </summary>
    [JsonPropertyName("min_ref_mc_seqno")]
    public uint MinRefMcSeqNo { get; init; }

    /// <summary>
    /// Information about the out message queue of this shard.
    /// </summary>
    [JsonPropertyName("out_msg_queue_info")]
    public required OutMsgQueueInfo OutMsgQueueInfo { get; init; }

    /// <summary>
    /// A flag indicating whether a split will in the next block of this shardchain.
    /// </summary>
    [JsonPropertyName("before_split")]
    public bool BeforeSplit { get; init; }

    /// <inheritdoc cref="Shard.ShardAccounts"/>
    [JsonPropertyName("accounts")]
    public ShardAccounts ShardAccounts { get; init; } = ShardAccounts.Empty;

    /// <summary>
    /// History of overload events for the shard.
    /// <para>Used for load balancing through sharding.</para>
    /// </summary>
    [JsonPropertyName("overload_history")]
    public ulong OverloadHistory { get; init; }

    /// <summary>
    /// History of underload events for the shard.
    /// <para>Used for load balancing through sharding.</para>
    /// </summary>
    [JsonPropertyName("underload_history")]
    public ulong UnderloadHistory { get; init; }

    /// <summary>
    /// Total balance for the shard.
    /// </summary>
    [JsonPropertyName("total_balance")]
    public CurrencyCollection TotalBalance { get; init; } = CurrencyCollection.Zero;

    /// <summary>
    /// Total validator fees for the shard.
    /// </summary>
    [JsonPropertyName("total_validator_fees")]
    public CurrencyCollection TotalValidatorFees { get; init; } = CurrencyCollection.Zero;

    /// <inheritdoc cref="ShardLibraries" path="/summary"/>
    [JsonPropertyName("libraries")]
    public ShardLibraries Libraries { get; } = ShardLibraries.Empty;

    /// <summary>
    /// A reference to the master block info.
    /// </summary>
    [JsonPropertyName("master_ref")]
    public BlockMasterInfo? MasterRef { get; init; }

    /// <summary>
    /// Custom extra data for the shard state.
    /// <para>This field is present only in the masterchain and contains all the masterchain-specific data.</para>
    /// </summary>
    [JsonPropertyName("custom")]
    public MasterchainStateExtra? Custom { get; init; }

    /// <inheritdoc/>
    public ShardStateUnsplit() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ShardStateUnsplit(ref CellSlice slice) : base(ref slice)
    {
        GlobalId = (NetworkType)slice.LoadInt32();
        ShardId = new(ref slice);
        SeqNo = slice.LoadUInt32();
        VertSeqNo = slice.LoadUInt32();
        GenUtime = slice.LoadUInt32();
        GenLt = slice.LoadUInt64();
        MinRefMcSeqNo = slice.LoadUInt32();
        OutMsgQueueInfo = slice.LoadRef<OutMsgQueueInfo>();
        BeforeSplit = slice.LoadBit();
        ShardAccounts = slice.LoadRef<ShardAccounts>();

        Cell cell = slice.LoadRef();

        if (!cell.IsExotic)
        {
            CellSlice innerSlice = cell.BeginParse();

            OverloadHistory = innerSlice.LoadUInt64();
            UnderloadHistory = innerSlice.LoadUInt64();
            TotalBalance = new(ref innerSlice);
            TotalValidatorFees = new(ref innerSlice);
            Libraries = new(ref innerSlice);
            MasterRef = innerSlice.LoadMaybe<BlockMasterInfo>();

            innerSlice.EndParse();
        }

        Custom = slice.LoadMaybeRef<MasterchainStateExtra>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreInt32((int)GlobalId);
        builder.StoreSchema(ShardId);
        builder.StoreUInt32(SeqNo);
        builder.StoreUInt32(VertSeqNo);
        builder.StoreUInt32(GenUtime);
        builder.StoreUInt64(GenLt);
        builder.StoreUInt32(MinRefMcSeqNo);
        builder.StoreRefSchema(OutMsgQueueInfo);
        builder.StoreBit(BeforeSplit);
        builder.StoreRefSchema(ShardAccounts);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreUInt64(OverloadHistory);
        innerBuilder.StoreUInt64(UnderloadHistory);
        innerBuilder.StoreSchema(TotalBalance);
        innerBuilder.StoreSchema(TotalValidatorFees);
        innerBuilder.StoreSchema(Libraries);
        innerBuilder.StoreMaybe(MasterRef);

        builder.StoreRef(innerBuilder.EndCell());
        builder.StoreMaybeRef(Custom);
    }
    public static ShardStateUnsplit Deserialize(ref CellSlice slice) => new(ref slice);
}