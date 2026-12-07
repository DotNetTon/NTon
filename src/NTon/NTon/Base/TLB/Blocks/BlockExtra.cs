using System.Text.Json.Serialization;
using NTon.Base.TLB.MessageQueue;
using NTon.TLB;

namespace NTon.Base.TLB.Blocks;

/// <summary>
/// The structure containing extra information about the block.
/// </summary>
/// <seealso href="https://docs.ton.org/v3/documentation/data-formats/tlb/block-layout#extrablockextra"/>
[TLBSchema(0x4A33F6FD, "block_extra " +
    "in_msg_descr:^InMsgDescr " +
    "out_msg_descr:^OutMsgDescr " +
    "account_blocks:^ShardAccountBlocks " +
    "rand_seed:bits256 " +
    "created_by:bits256 " +
    "custom:(Maybe ^McBlockExtra) " +
    "= BlockExtra"
)]
public record BlockExtra : OpCodeTLBSchema<BlockExtra>, IDeserializableTLBSchema<BlockExtra>
{
    /// <inheritdoc cref="InMsgDescriptor"/>
    [JsonPropertyName("in_msg_descr")]
    public InMsgDescriptor InMsgDescriptor { get; init; } = InMsgDescriptor.Empty;

    /// <inheritdoc cref="OutMsgDescriptor"/>
    [JsonPropertyName("out_msg_descr")]
    public OutMsgDescriptor OutMsgDescriptor { get; init; } = OutMsgDescriptor.Empty;

    /// <inheritdoc cref="ShardAccountBlocks"/>
    [JsonPropertyName("account_blocks")]
    public ShardAccountBlocks AccountBlocks { get; init; } = ShardAccountBlocks.Empty;

    /// <summary>
    /// The random seed for the block.
    /// </summary>
    [JsonPropertyName("rand_seed")]
    public Hash RandSeed { get; init; } = Hash.Zero;

    /// <summary>
    /// The entity (usually a validator's public key) that created the block.
    /// </summary>
    [JsonPropertyName("created_by")]
    public Hash CreatedBy { get; init; } = Hash.Zero;

    /// <summary>
    /// The structure containing extra information about the masterchain block.
    /// <para>This field is present only in the masterchain and contains all the masterchain-specific data.</para>
    /// </summary>
    [JsonPropertyName("custom")]
    public MasterchainBlockExtra? Custom { get; init; }

    /// <inheritdoc/>
    public BlockExtra() { }

    /// <inheritdoc/>
    public BlockExtra(ref CellSlice slice) : base(ref slice)
    {
        InMsgDescriptor = slice.LoadRef<InMsgDescriptor>();
        OutMsgDescriptor = slice.LoadRef<OutMsgDescriptor>();
        AccountBlocks = slice.LoadRef<ShardAccountBlocks>();
        RandSeed = new(ref slice);
        CreatedBy = new(ref slice);
        Custom = slice.LoadMaybeRef<MasterchainBlockExtra>();
    }
    public override int GetPayloadSize() => 545;
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreRefSchema(InMsgDescriptor);
        builder.StoreRefSchema(OutMsgDescriptor);
        builder.StoreRefSchema(AccountBlocks);
        builder.StoreSchema(RandSeed);
        builder.StoreSchema(CreatedBy);
        builder.StoreMaybeRef(Custom);
    }
    public static BlockExtra Deserialize(ref CellSlice slice) => new(ref slice);
}