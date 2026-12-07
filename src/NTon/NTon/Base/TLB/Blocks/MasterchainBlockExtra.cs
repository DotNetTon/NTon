using System.Text.Json.Serialization;
using NTon.Base.TLB.Config;
using NTon.Base.TLB.MessageQueue;
using NTon.Base.TLB.Shard;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.Blocks;

/// <summary>
/// The structure containing extra information about the masterchain block.
/// </summary>
/// <seealso href="https://docs.ton.org/v3/documentation/data-formats/tlb/block-layout#mcblockextra"/>
[TLBSchema("masterchain_block_extra#cca5 " +
    "key_block:(## 1) " +
    "shard_hashes:ShardHashes " +
    "shard_fees:ShardFees " +
    "^[ " +
    "prev_blk_signatures:(HashmapE 16 CryptoSignaturePair) " +
    "recover_create_msg:(Maybe ^InMsg) " +
    "mint_msg:(Maybe ^InMsg) " +
    "] " +
    "config:key_block?ConfigParams " +
    "= McBlockExtra"
)]
public record MasterchainBlockExtra : TLBSchema, IDeserializableTLBSchema<MasterchainBlockExtra>
{
    public const ushort OpCode = 0xCCA5;

    /// <summary>
    /// Flag indicating whether the block is a key block.
    /// </summary>
    [JsonPropertyName("key_block")]
    public bool KeyBlock { get; init; }

    /// <inheritdoc cref="Shard.ShardHashes"/>
    [JsonPropertyName("shard_hashes")]
    public ShardHashes ShardHashes { get; init; } = ShardHashes.Empty;

    /// <summary>
    /// The total fees collected from all shards in this block.
    /// </summary>
    [JsonPropertyName("shard_fees")]
    public ShardFees ShardFees { get; init; } = ShardFees.Empty;

    /// <summary>
    /// Previous block signatures.
    /// </summary>
    [JsonPropertyName("prev_blk_signatures")]
    public BlockSignaturesList PrevBlockSignatures { get; init; } = BlockSignaturesList.Empty;

    /// <summary>
    /// The message related to recovering extra-currencies, if any.
    /// </summary>
    [JsonPropertyName("recover_create_msg")]
    public InMsg? RecoverCreateMsg { get; init; }

    /// <summary>
    /// The message related to minting extra-currencies, if any.
    /// </summary>
    [JsonPropertyName("mint_msg")]
    public InMsg? MintMsg { get; init; }

    /// <summary>
    /// The actual configuration parameters for this block.
    /// <para>This field is present only if <see cref="KeyBlock"/> is set.</para>
    /// </summary>
    [JsonPropertyName("config")]
    public ConfigParams? ConfigParams { get; init; }

    /// <inheritdoc/>
    public MasterchainBlockExtra() { }

    /// <inheritdoc/>
    public MasterchainBlockExtra(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt16(), ref slice);

        KeyBlock = slice.LoadBit();
        ShardHashes = new(ref slice);
        ShardFees = new(ref slice);

        CellSlice innerSlice = slice.LoadRef().BeginParse(slice.Context);

        PrevBlockSignatures = new(ref innerSlice);
        RecoverCreateMsg = innerSlice.LoadMaybeRef<InMsg>();
        MintMsg = innerSlice.LoadMaybeRef<InMsg>();

        innerSlice.EndParse();

        if (KeyBlock)
            ConfigParams = new(ref slice);
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt16(OpCode);
        builder.StoreBit(KeyBlock);
        builder.StoreSchema(ShardHashes);
        builder.StoreSchema(ShardFees);

        CellBuilder innerBuilder = Cell.BeginCell();
        innerBuilder.StoreSchema(PrevBlockSignatures);
        innerBuilder.StoreMaybeRef(RecoverCreateMsg);
        innerBuilder.StoreMaybeRef(MintMsg);

        builder.StoreRef(innerBuilder.EndCell());

        if (KeyBlock)
        {
            if (ConfigParams is null)
                throw new ArgumentException($"Need to pass the parament {nameof(ConfigParams)}.");

            builder.StoreSchema(ConfigParams);
        }
    }
    public static MasterchainBlockExtra Deserialize(ref CellSlice slice) => new(ref slice);
}