using System.Buffers;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Force.Crc32;
using NTon.Base.TLB.Config;
using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonNode.SignatureSet;

public class ValidatorSubset : IReadOnlyCollection<ValidatorDescription>
{
    private const uint Magic = 0x901660ED;

    /// <summary>
    /// The sequence number of a Catchain block.
    /// </summary>
    public uint CatchainSeqNo { get; }

    /// <summary>
    /// The CRC32C hash of all validators in this subset.
    /// </summary>
    public uint SetHash { get; }

    /// <summary>
    /// The total weight of all validators in this subset.
    /// </summary>
    public ulong TotalWeight { get; }

    /// <summary>
    /// The number of all validators in this subset.
    /// </summary>
    public int Count => _validators.Count;

    private readonly Dictionary<Hash, ValidatorDescription> _validators;

    /// <summary>
    /// Initializes a new instance of the <see cref="ValidatorSubset"/>.
    /// </summary>
    /// <param name="catchainConfig">The Catchain configuration from the <see cref="IBlockchainConfig"/>.</param>
    /// <param name="validatorSet">The validator set from the <see cref="IBlockchainConfig"/>.</param>
    /// <param name="shardId">The shard identifier.</param>
    /// <param name="catchainSeqNo">The sequence number of a Catchain block.</param>
    public ValidatorSubset(
        CatchainConfig catchainConfig,
        ValidatorSet validatorSet,
        ShardId shardId,
        uint catchainSeqNo
    )
    {
        bool isMasterchain = shardId.Workchain == Workchain.Masterchain;
        int count = Math.Min(
            isMasterchain ? validatorSet.Main : catchainConfig.ShardValidatorsNum,
            validatorSet.Total
        );
        ulong totalWeight = 0;
        int bufferSize = 12 + 72 * count;
        byte[] crcBuffer = ArrayPool<byte>.Shared.Rent(bufferSize);
        _validators = new(count);

        try
        {
            Span<byte> crcSpan = crcBuffer.AsSpan(0, bufferSize);
            TLWriter crcWriter = new(crcSpan);

            crcWriter.Write(Magic);
            crcWriter.Write(catchainSeqNo);
            crcWriter.Write(count);

            if (count > 0)
            {
                Span<byte> buffer = stackalloc byte[ValidatorSetRandom.BufferSize];
                ValidatorSetRandom random = new(buffer, shardId, catchainSeqNo);

                if (isMasterchain)
                {
                    IReadOnlyList<ValidatorDescription> validatorsList = validatorSet.List;

                    if (catchainConfig.ShuffleMcValidators)
                    {
                        // shuffle mc validators from the head of the list
                        Span<int> indices = stackalloc int[count];

                        for (int i = 0; i < count; i++)
                        {
                            int j = (int)random.NextRanged((ulong)(i + 1)); // number 0 .. i
                            indices[i] = indices[j];
                            indices[j] = i;
                        }

                        for (int i = 0; i < count; i++)
                        {
                            ValidatorDescription entry = validatorsList[indices[i]];

                            totalWeight += entry.Weight;
                            AddValidator(entry, entry.Weight, ref crcWriter);
                        }
                    }
                    else
                    {
                        // simply take needed number of validators from the head of the list
                        for (int i = 0; i < count; i++)
                        {
                            ValidatorDescription entry = validatorsList[i];

                            totalWeight += entry.Weight;
                            AddValidator(entry, entry.Weight, ref crcWriter);
                        }
                    }
                }
                else
                {
                    Span<Hole> holesSpan = stackalloc Hole[count];
                    HolesBuffer holes = new(holesSpan);
                    ulong remainingWeight = validatorSet.TotalWeight;
                    totalWeight = (ulong)count;

                    for (int i = 0; i < count; i++)
                    {
                        // generate a pseudo-random number 0 .. total_wt-1
                        ulong p = holes.Adjust(random.NextRanged(remainingWeight));
                        ValidatorDescription entry = validatorSet.AtWeight(p, out ulong cumulativeWeight);

                        // NB: shardchain validator lists have all weights = 1
                        AddValidator(entry, 1, ref crcWriter);
                        remainingWeight -= entry.Weight;
                        holes.Add(cumulativeWeight, entry.Weight);
                    }
                }
            }

            crcWriter.EndWrite();

            CatchainSeqNo = catchainSeqNo;
            SetHash = Crc32CAlgorithm.Compute(crcSpan);
            TotalWeight = totalWeight;
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(crcBuffer);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void AddValidator(ValidatorDescription validator, ulong weight, ref TLWriter crcWriter)
    {
        _validators.Add(validator.PublicKey.Ed25519Key.GetHash(), validator);
        crcWriter.WriteSchema(validator.PublicKey.PubKey, false);
        crcWriter.Write(weight);
        crcWriter.WriteSchema(validator.AdnlAddress, false);
    }
    public bool TryGetValidator(Hash shortId, [NotNullWhen(true)] out ValidatorDescription? validator)
        => _validators.TryGetValue(shortId, out validator);
    public IEnumerator<ValidatorDescription> GetEnumerator() => _validators.Values.GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    private ref struct HolesBuffer(Span<Hole> buffer)
    {
        private readonly Span<Hole> _buffer = buffer;
        private int _count = 0;

        /// <summary>
        /// Adjust p skipping over holes (holes[0..holesCount) is sorted)
        /// </summary>
        public readonly ulong Adjust(ulong p)
        {
            for (int h = 0; h < _count; h++)
            {
                if (p < _buffer[h].CumWeight)
                    break;

                p += _buffer[h].Weight;
            }

            return p;
        }
        public void Add(ulong cumulativeWeight, ulong weight)
        {
            Hole newHole = new(cumulativeWeight, weight);
            int lo = 0, hi = _count;

            while (lo < hi)
            {
                int mid = (lo + hi) >> 1;
                Hole midHole = _buffer[mid];

                if (
                    midHole.CumWeight < cumulativeWeight ||
                    (midHole.CumWeight == cumulativeWeight && midHole.Weight < weight)
                )
                {
                    lo = mid + 1;
                }
                else
                {
                    hi = mid;
                }
            }

            if (lo < _count)
                _buffer.Slice(lo, _count - lo).CopyTo(_buffer[(lo + 1)..]);

            _buffer[lo] = newHole;
            _count++;
        }
    }
    private readonly struct Hole(ulong cumWeight, ulong weight)
    {
        public readonly ulong CumWeight = cumWeight;
        public readonly ulong Weight = weight;
    }
}