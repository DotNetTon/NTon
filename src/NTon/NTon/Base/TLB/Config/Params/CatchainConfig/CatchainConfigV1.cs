using NTon.TLB;

namespace NTon.Base.TLB.Config;

[TLBSchema("catchain_config#c1 " +
    "mc_catchain_lifetime:(## 32) { mc_catchain_lifetime >= 1 } " +
    "shard_catchain_lifetime:(## 32) { shard_catchain_lifetime >= 1 } " +
    "shard_validators_lifetime:(## 32) { shard_validators_lifetime >= 1 } " +
    "shard_validators_num:(## 32) { shard_validators_num >= 1 } " +
    "= CatchainConfig"
)]
public record CatchainConfigV1 : CatchainConfig
{
    internal const byte OpCode = 0xC1;

    /// <inheritdoc/>
    public CatchainConfigV1() { }

    /// <inheritdoc/>
    internal CatchainConfigV1(ref CellSlice slice) : base(ref slice)
    {
        McCatchainLifetime = slice.LoadUInt32();
        ShardCatchainLifetime = slice.LoadUInt32();
        ShardValidatorsLifetime = slice.LoadUInt32();
        ShardValidatorsNum = (ushort)slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 136;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt32(McCatchainLifetime);
        builder.StoreUInt32(ShardCatchainLifetime);
        builder.StoreUInt32(ShardValidatorsLifetime);
        builder.StoreUInt32(ShardValidatorsNum);
    }
}