using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Base.TLB.Shard;
using NTon.TLB;
using NTon.TonNode.TL;

namespace NTon.Base.TLB.Blocks;

/// <summary>
/// The full block data.
/// </summary>
/// <seealso href="https://docs.ton.org/v3/documentation/data-formats/tlb/block-layout"/>
[TLBSchema(0x11EF55AA, "block#11ef55aa " +
    "global_id:int32 " +
    "info:^BlockInfo " +
    "value_flow:^ValueFlow " +
    "state_update:^(MERKLE_UPDATE ShardState) " +
    "extra:^BlockExtra " +
    "= Block"
)]
public record Block : OpCodeTLBSchema<Block>, IDeserializableTLBSchema<Block>
{
    /// <summary>
    /// An ID of the network where this block is created.
    /// </summary>
    [JsonPropertyName("global_id")]
    public NetworkType GlobalId { get; init; }

    /// <inheritdoc cref="BlockInfo"/>
    [JsonPropertyName("info")]
    public required BlockInfo Info { get; init; }

    /// <inheritdoc cref="IValueFlow"/>
    [JsonPropertyName("value_flow")]
    public required IValueFlow ValueFlow { get; init; }

    /// <summary>
    /// The structure that represents the update of the shard state.
    /// </summary>
    [JsonPropertyName("state_update")]
    public required MerkleUpdate<IShardState> StateUpdate { get; init; }

    /// <inheritdoc cref="BlockExtra"/>
    [JsonPropertyName("extra")]
    public required BlockExtra Extra { get; init; }

    /// <inheritdoc/>
    public Block() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public Block(ref CellSlice slice) : base(ref slice)
    {
        GlobalId = (NetworkType)slice.LoadInt32();
        Info = slice.LoadRef<BlockInfo>();
        ValueFlow = slice.LoadRef<IValueFlow>();
        StateUpdate = slice.LoadRef<MerkleUpdate<IShardState>>();
        Extra = slice.LoadRef<BlockExtra>();
    }
    public override int GetPayloadSize() => 64;
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreInt32((int)GlobalId);
        builder.StoreRefSchema(Info);
        builder.StoreRefSchema(ValueFlow);
        builder.StoreRefSchema(StateUpdate);
        builder.StoreRefSchema(Extra);
    }
    public IReadOnlyList<TonNodeBlockIdExt> GetParentBlocks() => Info.GetParentBlocks();
    public TonNodeBlockIdExt GetBlockIdExt()
    {
        return new()
        {
            Workchain = Info.Shard.WorkchainId,
            Shard = Info.Shard.ShardId,
            SeqNo = Info.SeqNo,
            RootHash = GetHash(),
            FileHash = Hash.FromSha256Hash(ToCell().ToBoC().ToBytes())
        };
    }
    public static Block Deserialize(ref CellSlice slice) => new(ref slice);
}