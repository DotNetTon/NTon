using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.Shard;
using NTon.TLB;
using NTon.TonNode.TL;

namespace NTon.Base.TLB.Blocks;

/// <summary>
/// The structure containing information about the block, such as its version, sequence numbers, identifiers, and other flags.
/// </summary>
/// <seealso href="https://docs.ton.org/v3/documentation/data-formats/tlb/block-layout#infoblockinfo"/>
[TLBSchema(0x9BC7A987, "block_info#9bc7a987 " +
    "version:uint32 " +
    "not_master:(## 1) " +
    "after_merge:(## 1) " +
    "before_split:(## 1) " +
    "after_split:(## 1) " +
    "want_split:Bool " +
    "want_merge:Bool " +
    "key_block:Bool " +
    "vert_seqno_incr:(## 1) " +
    "flags:(## 8) { flags <= 1 } " +
    "seq_no:# " +
    "vert_seq_no:# { vert_seq_no >= vert_seqno_incr } { prev_seq_no:# } { ~prev_seq_no + 1 = seq_no } " +
    "shard:ShardIdent " +
    "gen_utime:uint32 " +
    "start_lt:uint64 " +
    "end_lt:uint64 " +
    "gen_validator_list_hash_short:uint32 " +
    "gen_catchain_seqno:uint32 " +
    "min_ref_mc_seqno:uint32 " +
    "prev_key_block_seqno:uint32 " +
    "gen_software:flags . 0?GlobalVersion " +
    "master_ref:not_master?^BlkMasterInfo " +
    "prev_ref:^(BlkPrevInfo after_merge) " +
    "prev_vert_ref:vert_seqno_incr?^(BlkPrevInfo 0) " +
    "= BlockInfo"
)]
public record BlockInfo : OpCodeTLBSchema<BlockInfo>, IDeserializableTLBSchema<BlockInfo>
{
    /// <summary>
    /// The version of the block structure.
    /// </summary>
    [JsonPropertyName("version")]
    public uint Version { get; init; }

    /// <summary>
    /// A flag indicating if this block is a masterchain block.
    /// </summary>
    [JsonPropertyName("not_master")]
    public bool NotMaster { get; init; }

    /// <summary>
    /// A flag indicating if this block was created right after the merge of two shardchains, so it has two parent blocks.
    /// </summary>
    [JsonPropertyName("after_merge")]
    public bool AfterMerge { get; init; }

    /// <summary>
    /// A flag indicating if this block was created right before the split of its shardchain.
    /// </summary>
    [JsonPropertyName("before_split")]
    public bool BeforeSplit { get; init; }

    /// <summary>
    /// A flag indicating if this block was created right after the split of its shardchain.
    /// </summary>
    [JsonPropertyName("after_split")]
    public bool AfterSplit { get; init; }

    /// <summary>
    /// A flag indicating whether a shardchain split is desired.
    /// </summary>
    [JsonPropertyName("want_split")]
    public bool WantSplit { get; init; }

    /// <summary>
    /// A flag indicating whether a shardchain merge is desired.
    /// </summary>
    [JsonPropertyName("want_merge")]
    public bool WantMerge { get; init; }

    /// <summary>
    /// A flag indicating if this block is a key block.
    /// </summary>
    [JsonPropertyName("key_block")]
    public bool KeyBlock { get; init; }

    /// <summary>
    /// Increment of the vertical sequence number.
    /// </summary>
    [JsonPropertyName("vert_seqno_incr")]
    public bool VertSeqnoIncr { get; init; }

    /// <summary>
    /// Additional flags for the block.
    /// </summary>
    [JsonPropertyName("flags")]
    public byte Flags
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 1, nameof(Flags));

            field = value;
        }
    }

    /// <summary>
    /// Sequence number related to the block.
    /// </summary>
    [JsonPropertyName("seq_no")]
    public uint SeqNo { get; init; }

    /// <summary>
    /// Vertical sequence number related to the block.
    /// </summary>
    [JsonPropertyName("vert_seq_no")]
    public uint VertSeqNo { get; init; }

    /// <summary>
    /// The identifier of the shard where this block belongs.
    /// </summary>
    [JsonPropertyName("shard")]
    public required ShardIdent Shard { get; init; }

    /// <summary>
    /// The generation time of the block.
    /// </summary>
    [JsonPropertyName("gen_utime")]
    public uint GenUTime { get; init; }

    /// <summary>
    /// Start logical time associated with the block.
    /// </summary>
    [JsonPropertyName("start_lt")]
    public ulong StartLt { get; init; }

    /// <summary>
    /// End logical time associated with the block.
    /// </summary>
    [JsonPropertyName("end_lt")]
    public ulong EndLt { get; init; }

    /// <summary>
    /// Short hash related to the list of validators at the moment of generation of this block.
    /// </summary>
    [JsonPropertyName("gen_validator_list_hash_short")]
    public uint GenValidatorListHashShort { get; init; }

    /// <summary>
    /// Catchain sequence number related to this block.
    /// </summary>
    [JsonPropertyName("gen_catchain_seqno")]
    public uint GenCatchainSeqNo { get; init; }

    /// <summary>
    /// Minimum sequence number of referenced masterchain block.
    /// </summary>
    [JsonPropertyName("min_ref_mc_seqno")]
    public uint MinRefMcSeqNo { get; init; }

    /// <summary>
    /// Sequence number of the previous key block.
    /// </summary>
    [JsonPropertyName("prev_key_block_seqno")]
    public uint PrevKeyBlockSeqNo { get; init; }

    /// <summary>
    /// The version of the software that generated the block.
    /// </summary>
    [JsonPropertyName("gen_software")]
    public GlobalVersion? GenSoftware { get; init; }

    /// <summary>
    /// A reference to the master block if the block is not a master.
    /// </summary>
    [JsonPropertyName("master_ref")]
    public BlockMasterInfo? MasterRef { get; init; }

    /// <summary>
    /// A reference to the previous block.
    /// </summary>
    [JsonPropertyName("prev_ref")]
    public required IBlockPrevInfo PrevRef { get; init; }

    /// <summary>
    /// A reference to the previous block in the vertical sequence if it exists.
    /// </summary>
    [JsonPropertyName("prev_vert_ref")]
    public PrevBlockInfo? PrevVertRef { get; init; }

    /// <inheritdoc/>
    public BlockInfo() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public BlockInfo(ref CellSlice slice) : base(ref slice)
    {
        Version = slice.LoadUInt32();
        NotMaster = slice.LoadBit();
        AfterMerge = slice.LoadBit();
        BeforeSplit = slice.LoadBit();
        AfterSplit = slice.LoadBit();
        WantSplit = slice.LoadBit();
        WantMerge = slice.LoadBit();
        KeyBlock = slice.LoadBit();
        VertSeqnoIncr = slice.LoadBit();
        Flags = slice.LoadUInt8();
        SeqNo = slice.LoadUInt32();
        VertSeqNo = slice.LoadUInt32();
        Shard = new(ref slice);
        GenUTime = slice.LoadUInt32();
        StartLt = slice.LoadUInt64();
        EndLt = slice.LoadUInt64();
        GenValidatorListHashShort = slice.LoadUInt32();
        GenCatchainSeqNo = slice.LoadUInt32();
        MinRefMcSeqNo = slice.LoadUInt32();
        PrevKeyBlockSeqNo = slice.LoadUInt32();

        if (Flags == 1)
            GenSoftware = new(ref slice);

        if (NotMaster)
            MasterRef = slice.LoadRef<BlockMasterInfo>();

        PrevRef = AfterMerge ? slice.LoadRef<PrevBlocksInfo>() : slice.LoadRef<PrevBlockInfo>();

        if (VertSeqnoIncr)
            PrevVertRef = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreUInt32(Version);
        builder.StoreBit(NotMaster);
        builder.StoreBit(AfterMerge);
        builder.StoreBit(BeforeSplit);
        builder.StoreBit(AfterSplit);
        builder.StoreBit(WantSplit);
        builder.StoreBit(WantMerge);
        builder.StoreBit(KeyBlock);
        builder.StoreBit(VertSeqnoIncr);
        builder.StoreUInt8(Flags);
        builder.StoreUInt32(SeqNo);
        builder.StoreUInt32(VertSeqNo);
        builder.StoreSchema(Shard);
        builder.StoreUInt32(GenUTime);
        builder.StoreUInt64(StartLt);
        builder.StoreUInt64(EndLt);
        builder.StoreUInt32(GenValidatorListHashShort);
        builder.StoreUInt32(GenCatchainSeqNo);
        builder.StoreUInt32(MinRefMcSeqNo);
        builder.StoreUInt32(PrevKeyBlockSeqNo);

        if (Flags == 1)
        {
            if (GenSoftware is null)
                throw new CellBuilderException($"Need to pass the parament {nameof(GenSoftware)}.", ref builder);

            builder.StoreSchema(GenSoftware);
        }

        if (NotMaster)
        {
            if (MasterRef is null)
                throw new CellBuilderException($"Need to pass the parament {nameof(MasterRef)}.", ref builder);

            builder.StoreRefSchema(MasterRef);
        }

        builder.StoreRefSchema(PrevRef);

        if (VertSeqnoIncr)
        {
            if (PrevVertRef is null)
                throw new CellBuilderException($"Need to pass the parament {nameof(PrevVertRef)}.", ref builder);

            builder.StoreRefSchema(PrevVertRef);
        }
    }
    public static BlockInfo Deserialize(ref CellSlice slice) => new(ref slice);
    public IReadOnlyList<TonNodeBlockIdExt> GetParentBlocks()
    {
        TonNodeBlockIdExt[] parents;

        if (!AfterMerge)
        {
            PrevBlockInfo prevBlockInfo = (PrevBlockInfo)PrevRef;

            parents =
            [
                new TonNodeBlockIdExt
                {
                    Workchain = Shard.WorkchainId,
                    Shard = !AfterSplit ? Shard.ShardId : Shard.GetParentShard(),
                    SeqNo = prevBlockInfo.Prev.SeqNo,
                    RootHash = prevBlockInfo.Prev.RootHash,
                    FileHash = prevBlockInfo.Prev.FileHash
                }
            ];
        }
        else
        {
            PrevBlocksInfo prevBlocksInfo = (PrevBlocksInfo)PrevRef;

            parents = [
                new TonNodeBlockIdExt
                {
                    Workchain = Shard.WorkchainId,
                    Shard = Shard.GetChildShard(true),
                    SeqNo = prevBlocksInfo.Prev1.SeqNo,
                    RootHash = prevBlocksInfo.Prev1.RootHash,
                    FileHash = prevBlocksInfo.Prev1.FileHash
                },
                new TonNodeBlockIdExt
                {
                    Workchain = Shard.WorkchainId,
                    Shard = Shard.GetChildShard(false),
                    SeqNo = prevBlocksInfo.Prev2.SeqNo,
                    RootHash = prevBlocksInfo.Prev2.RootHash,
                    FileHash = prevBlocksInfo.Prev2.FileHash
                }
            ];
        }

        return parents.AsReadOnly();
    }
}