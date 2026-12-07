using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Blocks;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.Currency;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Shard;

[TLBSchema("masterchain_state_extra#cc26 " +
    "shard_hashes:ShardHashes " +
    "config:ConfigParams " +
    "^[ " +
    "flags:(## 16) { flags <= 1 } " +
    "validator_info:ValidatorInfo " +
    "prev_blocks:OldMcBlocksInfo " +
    "after_key_block:Bool " +
    "last_key_block:(Maybe ExtBlkRef) " +
    "block_create_stats:(flags . 0)?BlockCreateStats " +
    "] " +
    "global_balance:CurrencyCollection " +
    "= McStateExtra"
)]
public record MasterchainStateExtra : TLBSchema, IDeserializableTLBSchema<MasterchainStateExtra>
{
    public const ushort OpCode = 0xCC26;

    [JsonPropertyName("shard_hashes")]
    public ShardHashes ShardHashes { get; init; } = ShardHashes.Empty;

    [JsonPropertyName("config")]
    public required ConfigParams Config { get; init; }

    [JsonPropertyName("flags")]
    public ushort Flags
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 1, nameof(Flags));

            field = value;
        }
    }

    [JsonPropertyName("validator_info")]
    public required ValidatorInfo ValidatorInfo { get; init; }

    [JsonPropertyName("prev_blocks")]
    public OldMcBlocksInfo PrevBlocks { get; init; } = OldMcBlocksInfo.Empty;

    [JsonPropertyName("after_key_block")]
    public bool AfterKeyBlock { get; init; }

    [JsonPropertyName("last_key_block")]
    public ExtBlockRef? LastKeyBlock { get; init; }

    [JsonPropertyName("block_create_stats")]
    public BlockCreateStats? BlockCreateStats { get; init; }

    [JsonPropertyName("global_balance")]
    public CurrencyCollection GlobalBalance { get; init; } = CurrencyCollection.Zero;

    /// <inheritdoc/>
    public MasterchainStateExtra() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public MasterchainStateExtra(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt16(), ref slice);

        ShardHashes = new(ref slice);
        Config = new(ref slice);

        CellSlice innerSlice = slice.LoadRef().BeginParse();

        Flags = innerSlice.LoadUInt16();
        ValidatorInfo = new(ref innerSlice);
        PrevBlocks = new(ref innerSlice);
        AfterKeyBlock = innerSlice.LoadBit();
        LastKeyBlock = innerSlice.LoadMaybe<ExtBlockRef>();
        BlockCreateStats = Flags == 1 ? innerSlice.Load<BlockCreateStats>() : null;

        innerSlice.EndParse();

        GlobalBalance = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt16(OpCode);
        builder.StoreSchema(ShardHashes);
        builder.StoreSchema(Config);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreSchema(ValidatorInfo);
        innerBuilder.StoreSchema(PrevBlocks);
        innerBuilder.StoreBit(AfterKeyBlock);
        innerBuilder.StoreMaybe(LastKeyBlock);

        if (Flags == 1)
        {
            if (BlockCreateStats == null)
                throw new ArgumentException($"Need to pass the parament {nameof(BlockCreateStats)}.");

            innerBuilder.StoreSchema(BlockCreateStats);
        }

        builder.StoreRef(innerBuilder.EndCell());
        builder.StoreSchema(GlobalBalance);
    }
    public static MasterchainStateExtra Deserialize(ref CellSlice slice) => new(ref slice);
}