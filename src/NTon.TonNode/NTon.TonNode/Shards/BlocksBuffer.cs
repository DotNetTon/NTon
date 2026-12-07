using System.Diagnostics.CodeAnalysis;

namespace NTon.TonNode;

/// <summary>
/// Represents a fixed-capacity circular buffer of blocks indexed by sequential sequence numbers.
/// </summary>
/// <remarks>
/// Blocks are added in sequential order. When the buffer reaches its capacity,
/// adding a new block overwrites the oldest block.
/// The buffer supports concurrent reads while a single thread performs writes.
/// A read may return <see langword="false"/> if the requested block is overwritten while the lookup is in progress.
/// </remarks>
public class BlocksBuffer
{
    /// <summary>
    /// Gets the maximum number of blocks the buffer can store.
    /// </summary>
    public int Capacity { get; }

    /// <summary>
    /// Gets the number of blocks currently stored in the buffer.
    /// </summary>
    public int Count { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the buffer is empty.
    /// </summary>
    public bool IsEmpty { get; private set; } = true;

    /// <summary>
    /// Gets a value indicating whether the buffer has reached its capacity.
    /// Once set to <see langword="true"/>, this property remains true.
    /// </summary>
    public bool IsFull { get; private set; }

    /// <summary>
    /// Gets the sequence number of the oldest block currently stored in the buffer.
    /// </summary>
    public uint MinSeqNo { get; private set; }

    /// <summary>
    /// Gets the sequence number of the newest block added to the buffer.
    /// </summary>
    public uint MaxSeqNo { get; private set; }

    /// <summary>
    /// Gets the block associated with the specified sequence number.
    /// </summary>
    /// <param name="seqNo">The sequence number of the requested block.</param>
    /// <returns>The block associated with the specified sequence number.</returns>
    /// <exception cref="KeyNotFoundException">
    /// The specified sequence number is not present in the buffer.
    /// </exception>
    public BlockData this[uint seqNo] => TryGetValue(seqNo, out BlockData? blockData)
        ? blockData
        : throw new KeyNotFoundException($"Block with sequence number '{seqNo}' not found.");

    /// <summary>
    /// Stores the blocks in a fixed-size circular array.
    /// </summary>
    private readonly BlockData[] _values;

    /// <summary>
    /// Points to the array index where the next block will be written.
    /// When the buffer is full, this also identifies the oldest block.
    /// </summary>
    private int _head;

    /// <summary>
    /// Initializes a new instance of the <see cref="BlocksBuffer"/> class.
    /// </summary>
    /// <param name="capacity">The maximum number of blocks the buffer can store.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="capacity"/> is less than or equal to zero.
    /// </exception>
    public BlocksBuffer(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);

        _values = new BlockData[capacity];
        Capacity = capacity;
    }

    /// <summary>
    /// Adds a block to the buffer.
    /// </summary>
    /// <remarks>
    /// Blocks must be added in strictly sequential order.
    /// If the buffer is full, the oldest block is overwritten.
    /// </remarks>
    /// <param name="blockData">The block to add.</param>
    /// <exception cref="ArgumentException">
    /// The block has the same sequence number as the most recently added block.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// The block's sequence number is not the expected next sequence number.
    /// </exception>
    public void Add(BlockData blockData)
    {
        uint seqNo = blockData.Id.SeqNo;

        if (IsEmpty)
        {
            // Initialize the sequence number range with the first block.
            MinSeqNo = MaxSeqNo = seqNo;
            IsEmpty = false;
        }
        else
        {
            // Ensure that the new block follows the previous block sequentially.
            MaxSeqNo = (seqNo - MaxSeqNo) switch
            {
                0 => throw new ArgumentException(
                    $"Duplicate sequence number '{seqNo}'. " +
                    $"Current range: [{MinSeqNo}..{MaxSeqNo}], Count: {Count}/{Capacity}.",
                    nameof(blockData)
                ),
                1 => seqNo,
                _ => throw new ArgumentOutOfRangeException(
                    nameof(blockData),
                    seqNo,
                    $"Sequence number must be sequential. Expected: {MaxSeqNo + 1}."
                )
            };
        }

        // Write the block at the current head position.
        _values[_head] = blockData;

        // Advance the head and wrap around when the end of the array is reached.
        if (++_head == Capacity)
            _head = 0;

        if (Count < Capacity)
        {
            // Increase the number of stored blocks until the buffer is full.
            if (++Count == Capacity)
                IsFull = true;
        }
        else
        {
            // The oldest block has been overwritten, so advance the minimum sequence number.
            MinSeqNo++;
        }
    }

    /// <summary>
    /// Determines whether the buffer contains the specified sequence number
    /// according to its current sequence number range.
    /// </summary>
    /// <param name="seqNo">The sequence number to locate.</param>
    /// <returns>
    /// <see langword="true"/> if the sequence number falls within the buffer's range;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    public bool ContainsKey(uint seqNo) => !IsEmpty && MinSeqNo <= seqNo && seqNo <= MaxSeqNo;

    /// <summary>
    /// Attempts to retrieve the block associated with the specified sequence number.
    /// </summary>
    /// <param name="seqNo">The sequence number of the requested block.</param>
    /// <param name="blockData">
    /// When this method returns, contains the requested block if it was found;
    /// otherwise, <see langword="null"/>.
    /// </param>
    /// <returns>
    /// <see langword="true"/> if the requested block was found and its sequence number
    /// matches the requested value; otherwise, <see langword="false"/>.
    /// </returns>
    public bool TryGetValue(uint seqNo, [NotNullWhen(true)] out BlockData? blockData)
    {
        if (ContainsKey(seqNo))
        {
            // Calculate the block's logical offset from the oldest sequence number.
            int index = (int)(seqNo - MinSeqNo);

            if (IsFull)
            {
                // Translate the logical offset into a physical array index.
                index += _head;

                // Wrap around if the calculated index exceeds the array bounds.
                if (index >= Capacity)
                    index -= Capacity;
            }

            blockData = _values[index];

            // Verify that the slot still contains the requested block.
            // This helps detect cases where the block was overwritten during the lookup.
            if (blockData.Id.SeqNo == seqNo)
                return true;
        }

        blockData = null;

        return false;
    }
}