using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.TonNode.TL;

namespace NTon.Base.TLB.Shard;

[TLBSchema("shard_descr#b " +
    "seq_no:uint32 " +
    "reg_mc_seqno:uint32 " +
    "start_lt:uint64 " +
    "end_lt:uint64 " +
    "root_hash:bits256 " +
    "file_hash:bits256 " +
    "before_split:Bool " +
    "before_merge:Bool " +
    "want_split:Bool " +
    "want_merge:Bool " +
    "nx_cc_updated:Bool " +
    "flags:(## 3) { flags = 0 } " +
    "next_catchain_seqno:uint32 " +
    "next_validator_shard:uint64 " +
    "min_ref_mc_seqno:uint32 " +
    "gen_utime:uint32 " +
    "split_merge_at:FutureSplitMerge " +
    "fees_collected:CurrencyCollection " +
    "funds_created:CurrencyCollection " +
    "= ShardDescr"
)]
[TLBSchema("shard_descr_new#a " +
    "seq_no:uint32 " +
    "reg_mc_seqno:uint32 " +
    "start_lt:uint64 " +
    "end_lt:uint64 " +
    "root_hash:bits256 " +
    "file_hash:bits256 " +
    "before_split:Bool " +
    "before_merge:Bool " +
    "want_split:Bool " +
    "want_merge:Bool " +
    "nx_cc_updated:Bool " +
    "flags:(## 3) { flags = 0 } " +
    "next_catchain_seqno:uint32 " +
    "next_validator_shard:uint64 " +
    "min_ref_mc_seqno:uint32 " +
    "gen_utime:uint32 " +
    "split_merge_at:FutureSplitMerge " +
    "^[ " +
    "fees_collected:CurrencyCollection " +
    "funds_created:CurrencyCollection " +
    "] " +
    "= ShardDescr"
)]
public record ShardDescription : TLBSchema, IDeserializableTLBSchema<ShardDescription>
{
    internal const byte OpCode1 = 0xA;
    internal const byte OpCode2 = 0xB;

    /// <summary>
    /// The number of bits needed to store fields: OpCode, seq_no ... gen_utime.
    /// </summary>
    private const int StableBits = 866;

    [JsonPropertyName("seq_no")]
    public uint SeqNo { get; init; }

    [JsonPropertyName("reg_mc_seqno")]
    public uint RegMcSeqNo { get; init; }

    [JsonPropertyName("start_lt")]
    public ulong StartLt { get; init; }

    [JsonPropertyName("end_lt")]
    public ulong EndLt { get; init; }

    [JsonPropertyName("root_hash")]
    public Hash RootHash { get; init; } = Hash.Zero;

    [JsonPropertyName("file_hash")]
    public Hash FileHash { get; init; } = Hash.Zero;

    [JsonPropertyName("before_split")]
    public bool BeforeSplit { get; init; }

    [JsonPropertyName("before_merge")]
    public bool BeforeMerge { get; init; }

    [JsonPropertyName("want_split")]
    public bool WantSplit { get; init; }

    [JsonPropertyName("want_merge")]
    public bool WantMerge { get; init; }

    [JsonPropertyName("nx_cc_updated")]
    public bool NextCatchainUpdated { get; init; }

    [JsonPropertyName("flags")]
    public byte Flags
    {
        get;
        private init
        {
            ArgumentOutOfRangeException.ThrowIfNotEqual(value, 0, nameof(Flags));

            field = value;
        }
    }

    [JsonPropertyName("next_catchain_seqno")]
    public uint NextCatchainSeqNo { get; init; }

    [JsonPropertyName("next_validator_shard")]
    public long NextValidatorShard { get; init; }

    [JsonPropertyName("min_ref_mc_seqno")]
    public uint MinRefMcSeqNo { get; init; }

    [JsonPropertyName("gen_utime")]
    public uint GenUtime { get; init; }

    [JsonPropertyName("split_merge_at")]
    public FutureSplitMerge SplitMergeAt { get; init; } = FutureNone.Instance;

    [JsonPropertyName("fees_collected")]
    public CurrencyCollection FeesCollected { get; init; } = CurrencyCollection.Zero;

    [JsonPropertyName("funds_created")]
    public CurrencyCollection FundsCreated { get; init; } = CurrencyCollection.Zero;

    /// <inheritdoc/>
    public ShardDescription() { }

    /// <inheritdoc/>
    public ShardDescription(ref CellSlice slice) : base(ref slice)
    {
        byte schema = slice.LoadUInt8(4);

        if (schema != OpCode1 && schema != OpCode2)
            throw OpCodeTLBSchemaExtensions.OpCodeInvalidException([OpCode1, OpCode2], schema, ref slice);

        SeqNo = slice.LoadUInt32();
        RegMcSeqNo = slice.LoadUInt32();
        StartLt = slice.LoadUInt64();
        EndLt = slice.LoadUInt64();
        RootHash = new(ref slice);
        FileHash = new(ref slice);
        BeforeSplit = slice.LoadBit();
        BeforeMerge = slice.LoadBit();
        WantSplit = slice.LoadBit();
        WantMerge = slice.LoadBit();
        NextCatchainUpdated = slice.LoadBit();
        Flags = slice.LoadUInt8(3);
        NextCatchainSeqNo = slice.LoadUInt32();
        NextValidatorShard = slice.LoadInt64();
        MinRefMcSeqNo = slice.LoadUInt32();
        GenUtime = slice.LoadUInt32();
        SplitMergeAt = slice.Load<FutureSplitMerge>();

        if (schema == OpCode1)
            slice = slice.LoadRef().BeginParse();

        FeesCollected = new(ref slice);
        FundsCreated = new(ref slice);

        if (schema == OpCode1)
            slice.EndParse();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        int variableBits = SplitMergeAt.GetPayloadSize() + FeesCollected.GetPayloadSize() + FundsCreated.GetPayloadSize();
        byte opCode = StableBits + variableBits > builder.BitsAvailable ? OpCode1 : OpCode2;

        builder.StoreUInt8(OpCode1, 4);
        builder.StoreUInt32(SeqNo);
        builder.StoreUInt32(RegMcSeqNo);
        builder.StoreUInt64(StartLt);
        builder.StoreUInt64(EndLt);
        builder.StoreSchema(RootHash);
        builder.StoreSchema(FileHash);
        builder.StoreBit(BeforeSplit);
        builder.StoreBit(BeforeMerge);
        builder.StoreBit(WantSplit);
        builder.StoreBit(WantMerge);
        builder.StoreBit(NextCatchainUpdated);
        builder.StoreUInt8(Flags, 3);
        builder.StoreUInt32(NextCatchainSeqNo);
        builder.StoreInt64(NextValidatorShard);
        builder.StoreUInt32(MinRefMcSeqNo);
        builder.StoreUInt32(GenUtime);
        builder.StoreSchema(SplitMergeAt);

        if (opCode == OpCode2)
        {
            builder.StoreSchema(FeesCollected);
            builder.StoreSchema(FundsCreated);
        }
        else
        {
            CellBuilder innerBuilder = Cell.BeginCell();
            innerBuilder.StoreSchema(FeesCollected);
            innerBuilder.StoreSchema(FundsCreated);

            builder.StoreRef(innerBuilder.EndCell());
        }
    }
    public TonNodeBlockIdExt GetBlockIdExt(Workchain workchain)
    {
        return new()
        {
            Workchain = workchain,
            Shard = NextValidatorShard,
            SeqNo = SeqNo,
            RootHash = RootHash,
            FileHash = FileHash
        };
    }
    public static ShardDescription Deserialize(ref CellSlice slice) => new(ref slice);
}