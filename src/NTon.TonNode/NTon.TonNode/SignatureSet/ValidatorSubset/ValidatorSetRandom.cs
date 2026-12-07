using System.Buffers.Binary;
using System.Security.Cryptography;
using NTon.TonNode.TL;

namespace NTon.TonNode.SignatureSet;

public ref struct ValidatorSetRandom
{
    public const int BufferSize = 112; // hash + seed + shard + workchain + ccSeqno
    private const int DataSize = 48;
    private const int SeedOffset = SHA512.HashSizeInBytes;
    private const int ShardOffset = SeedOffset + Hash.BytesSize;
    private const int WorkchainOffset = ShardOffset + 8;
    private const int SeqNoOffset = WorkchainOffset + 4;

    private readonly Span<byte> _buffer;
    private int _pos;
    private int _limit;

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidatorSetRandom"/>.
    /// </summary>
    /// <param name="buffer">The bytes buffer. A stack-allocated buffer with length <see cref="BufferSize"/> is preferred.</param>
    /// <param name="shardId">The shard identifier.</param>
    /// <param name="catchainSeqNo">The sequence number of a Catchain block.</param>
    public ValidatorSetRandom(Span<byte> buffer, ShardId shardId, uint catchainSeqNo)
    {
        _buffer = buffer;
        _buffer.Clear();

        BinaryPrimitives.WriteInt64BigEndian(_buffer.Slice(ShardOffset, 8), shardId.Shard);
        BinaryPrimitives.WriteInt32BigEndian(_buffer.Slice(WorkchainOffset, 4), (int)shardId.Workchain);
        BinaryPrimitives.WriteUInt32BigEndian(_buffer.Slice(SeqNoOffset, 4), catchainSeqNo);
    }
    public ValidatorSetRandom(Span<byte> buffer, ShardId shardId, uint catchainSeqNo, Hash seed)
        : this(buffer, shardId, catchainSeqNo)
    {
        seed.AsSpan().CopyTo(_buffer.Slice(SeedOffset, Hash.BytesSize));
    }
    public ulong NextUlong()
    {
        if (_pos < _limit)
            return BinaryPrimitives.ReadUInt64BigEndian(_buffer.Slice(_pos++ * 8, 8));

        HashData();
        IncrSeed();

        _pos = 1;
        _limit = 8;

        return BinaryPrimitives.ReadUInt64BigEndian(_buffer[..8]);
    }
    public ulong NextRanged(ulong range)
    {
        ArgumentOutOfRangeException.ThrowIfZero(range);

        UInt128 y = NextUlong();

        return (ulong)(y * range >> 64);
    }
    private readonly void IncrSeed()
    {
        Span<byte> seed = _buffer.Slice(SeedOffset, Hash.BytesSize);

        for (int i = 31; i >= 0; i--)
        {
            seed[i]++;

            if (seed[i] != 0)
                break;
        }
    }
    private readonly void HashData()
    {
        SHA512.HashData(
            _buffer.Slice(SeedOffset, DataSize), // data slice
            _buffer[..SeedOffset] // hash slice
        );
    }
}