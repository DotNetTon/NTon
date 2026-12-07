using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.Utils;

namespace NTon.Base.TLB.Config;

[TLBSchema("catchain_config_new#c2 " +
    "flags:(## 7) { flags = 0 } " +
    "shuffle_mc_validators:Bool " +
    "mc_catchain_lifetime:(## 32) { mc_catchain_lifetime >= 1 } " +
    "shard_catchain_lifetime:(## 32) { shard_catchain_lifetime >= 1 } " +
    "shard_validators_lifetime:(## 32) { shard_validators_lifetime >= 1 } " +
    "shard_validators_num:(## 32) { shard_validators_num >= 1 } " +
    "= CatchainConfig"
)]
public record CatchainConfigV2 : CatchainConfig
{
    internal const byte OpCode = 0xC2;

    /// <summary>
    /// A general field that can be used to set various binary parameters.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("flags")]
    public byte Flags
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNotEqual(value, 0, nameof(Flags));

            field = value;
        }
    }

    /// <inheritdoc/>
    public CatchainConfigV2() { }

    /// <inheritdoc/>
    internal CatchainConfigV2(ref CellSlice slice) : base(ref slice)
    {
        Flags = slice.LoadUInt8(7);
        ShuffleMcValidators = slice.LoadBit();
        McCatchainLifetime = slice.LoadUInt32();
        ShardCatchainLifetime = slice.LoadUInt32();
        ShardValidatorsLifetime = slice.LoadUInt32();
        ShardValidatorsNum = (ushort)slice.LoadUInt32();
    }
    public override int GetPayloadSize() => 144;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode);
        builder.StoreUInt8((byte)((Flags << 1) | ShuffleMcValidators.ToInt()));
        builder.StoreUInt32(McCatchainLifetime);
        builder.StoreUInt32(ShardCatchainLifetime);
        builder.StoreUInt32(ShardValidatorsLifetime);
        builder.StoreUInt32(ShardValidatorsNum);
    }
}