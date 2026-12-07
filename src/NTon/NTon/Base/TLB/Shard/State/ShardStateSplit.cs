using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Shard;

/// <summary>
/// The structure containing either information about left and right splitted parts of shard.
/// </summary>
/// <seealso href="https://docs.ton.org/v3/documentation/data-formats/tlb/block-layout#shardstate-splitted"/>
[TLBSchema(0x5f327da5, "split_state#5f327da5 left:^ShardStateUnsplit right:^ShardStateUnsplit = ShardState")]
public record ShardStateSplit :
    OpCodeTLBSchema<ShardStateSplit>,
    IDeserializableTLBSchema<ShardStateSplit>,
    IShardState
{
    /// <summary>
    /// The state of the left split shard.
    /// </summary>
    [JsonPropertyName("left")]
    public required ShardStateUnsplit Left { get; init; }

    /// <summary>
    /// The state of the right split shard.
    /// </summary>
    [JsonPropertyName("right")]
    public required ShardStateUnsplit Right { get; init; }

    /// <inheritdoc/>
    public ShardStateSplit() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public ShardStateSplit(ref CellSlice slice) : base(ref slice)
    {
        Left = slice.LoadRef<ShardStateUnsplit>();
        Right = slice.LoadRef<ShardStateUnsplit>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        base.Serialize(ref builder);
        builder.StoreRefSchema(Left);
        builder.StoreRefSchema(Right);
    }
    public static ShardStateSplit Deserialize(ref CellSlice slice) => new(ref slice);
}