using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("new_consensus_config_all#10 " +
    "mc:(Maybe ^NewConsensusConfig) " +
    "shard:(Maybe ^NewConsensusConfig) " +
    "= NewConsensusConfigAll"
)]
public record SimplexConfigAll : TLBSchema, IDeserializableTLBSchema<SimplexConfigAll>
{
    internal const byte OpCode = 0x10;

    /// <summary>
    /// Config for the masterchain.
    /// </summary>
    [JsonPropertyName("mc")]
    public ISimplexConfig? Masterchain { get; init; } = new SimplexConfigV2();

    /// <summary>
    /// Config for shardchains (all non-masterchain workchains).
    /// </summary>
    [JsonPropertyName("shard")]
    public ISimplexConfig? Shard { get; init; } = new SimplexConfigV2();

    /// <inheritdoc/>
    public SimplexConfigAll() { }

    /// <inheritdoc/>
    public SimplexConfigAll(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(), ref slice);

        Masterchain = slice.LoadMaybeRef<ISimplexConfig>();
        Shard = slice.LoadMaybeRef<ISimplexConfig>();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreMaybeRef(Masterchain);
        builder.StoreMaybeRef(Shard);
    }
    public static SimplexConfigAll Deserialize(ref CellSlice slice) => new(ref slice);
}