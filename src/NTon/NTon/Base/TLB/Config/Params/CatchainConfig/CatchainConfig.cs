using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// This parameter provides the configuration for the Catchain protocol in the TON Blockchain.
/// Catchain is the lowest level consensus protocol used in TON to achieve agreement among validators.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config#param-28-catchain-config"/>
public abstract record CatchainConfig : TLBSchema, IDeserializableTLBSchema<CatchainConfig>
{
    /// <summary>
    /// Indicating whether to shuffle the masterchain validators or not.
    /// </summary>
    [JsonPropertyName("shuffle_mc_validators")]
    public bool ShuffleMcValidators { get; init; }

    /// <summary>
    /// The lifetime of masterchain’s Catchain groups in seconds.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("mc_catchain_lifetime")]
    public uint McCatchainLifetime
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, nameof(McCatchainLifetime));

            field = value;
        }
    }

    /// <summary>
    /// The lifetime of shardchain’s Catchain groups in seconds.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("shard_catchain_lifetime")]
    public uint ShardCatchainLifetime
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, nameof(ShardCatchainLifetime));

            field = value;
        }
    }

    /// <summary>
    /// The lifetime of a shardchain’s validators group in seconds.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("shard_validators_lifetime")]
    public uint ShardValidatorsLifetime
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, nameof(ShardValidatorsLifetime));

            field = value;
        }
    }

    /// <summary>
    /// The number of validators in each shardchain validation group.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"/>
    [JsonPropertyName("shard_validators_num")]
    public ushort ShardValidatorsNum
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, nameof(ShardValidatorsNum));

            field = value;
        }
    }

    /// <inheritdoc/>
    public CatchainConfig() { }

    /// <inheritdoc/>
    internal CatchainConfig(ref CellSlice slice) : base(ref slice) { }
    static CatchainConfig IDeserializableTLBSchema<CatchainConfig>.Deserialize(ref CellSlice slice)
    {
        byte opCode = slice.LoadUInt8();

        return opCode switch
        {
            CatchainConfigV1.OpCode => new CatchainConfigV1(ref slice),
            CatchainConfigV2.OpCode => new CatchainConfigV2(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    CatchainConfigV1.OpCode,
                    CatchainConfigV2.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}