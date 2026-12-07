using System.Buffers.Binary;
using System.Numerics;
using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.Utils;

namespace NTon.Base.TLB.Shard;

/// <summary>
/// The identifier of a shard.
/// </summary>
/// <seealso href="https://docs.ton.org/v3/documentation/smart-contracts/shards/shards-intro"/>
[TLBSchema("shard_ident$00 " +
    "shard_pfx_bits:(#<= 60) " +
    "workchain_id:int32 " +
    "shard_prefix:uint64 " +
    "= ShardIdent"
)]
public record ShardIdent : TLBSchema, IDeserializableTLBSchema<ShardIdent>
{
    internal const byte OpCode = 0b00;
    private const int ShardPrefixBitsLength = 6;

    [JsonPropertyName("shard_pfx_bits")]
    public byte ShardPrefixBits
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 60, nameof(ShardPrefixBits));

            field = value;
        }
    }

    [JsonPropertyName("workchain_id")]
    public Workchain WorkchainId { get; init; }

    [JsonPropertyName("shard_prefix")]
    public ulong ShardPrefix { get; init; }

    [JsonIgnore]
    public ulong ShortShardPrefix
    {
        get
        {
            _shortShardPfx ??= ShardPrefixBits > 0
                ? ShardPrefix >> (BitsHelper.BitsInLong - ShardPrefixBits)
                : 0;

            return _shortShardPfx.Value;
        }
    }

    [JsonIgnore]
    public long ShardId => _shardId ??= (long)(ShardPrefix | (1UL << (63 - ShardPrefixBits)));

    private ulong? _shortShardPfx;
    private long? _shardId;

    /// <inheritdoc/>
    public ShardIdent() { }

    /// <summary>
    /// Initializes a new instance of a <see cref="ShardIdent"/> from a shard ID.
    /// </summary>
    /// <param name="shardId">The shard ID.</param>
    public ShardIdent(long shardId)
    {
        ulong unsignedShardId = (ulong)shardId;
        byte shardPrefixBits = (byte)(63 - BitOperations.TrailingZeroCount(unsignedShardId));

        _shardId = shardId;
        ShardPrefixBits = shardPrefixBits;
        ShardPrefix = unsignedShardId- (1UL << (63 - shardPrefixBits));
    }

    /// <inheritdoc/>
    public ShardIdent(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt8(2), ref slice);

        ShardPrefixBits = slice.LoadUInt8(ShardPrefixBitsLength);
        WorkchainId = (Workchain)slice.LoadInt32();
        ShardPrefix = slice.LoadUInt64();
    }
    public override int GetPayloadSize() => 104;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(OpCode, 2);
        builder.StoreUInt8(ShardPrefixBits, ShardPrefixBitsLength);
        builder.StoreInt32((int)WorkchainId);
        builder.StoreUInt64(ShardPrefix);
    }
    public static ShardIdent Deserialize(ref CellSlice slice) => new(ref slice);
    public virtual bool Equals(ShardIdent? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return other.WorkchainId == WorkchainId && other.ShardId == ShardId;
    }
    public override int GetHashCode() => (int)WorkchainId ^ ShardId.GetHashCode();
    public bool ContainsAccount(IAddress address)
    {
        int prefixBits = ShardPrefixBits;

        if (prefixBits == 0)
            return true;

        ulong accountPrefix = prefixBits < BitsHelper.BitsInByte
            ? (ulong)(address.Address.AsSpan()[0] >> (BitsHelper.BitsInByte - prefixBits))
            : BinaryPrimitives.ReadUInt64BigEndian(address.Address.AsSpan()) >> (BitsHelper.BitsInLong - prefixBits);

        return accountPrefix == ShortShardPrefix;
    }
    public long GetParentShard()
    {
        long shard = ShardId;
        long x = LowerBit(shard);

        return (shard - x) | (x << 1);
    }
    public long GetChildShard(bool isLeftShard)
    {
        long shard = ShardId;
        long x = LowerBit(shard) >> 1;

        return isLeftShard ? shard - x : shard + x;
    }
    private static long LowerBit(long value) => value & (~value + 1);
}