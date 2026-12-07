using NTon.TonNode.TL;

namespace NTon.TonNode.Tests.Shards;

public class BlocksBufferTest
{
    private readonly BlocksBuffer _buffer = new(25);

    [Fact]
    public void Empty()
    {
        Assert.Equal(0, _buffer.Count);
        Assert.True(_buffer.IsEmpty);
        Assert.False(_buffer.IsFull);
        Assert.Equal(0U, _buffer.MinSeqNo);
        Assert.Equal(0U, _buffer.MaxSeqNo);
        Assert.False(_buffer.ContainsKey(0));
        Assert.False(_buffer.TryGetValue(0, out BlockData? blockData));
        Assert.Null(blockData);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void WrongCapacity(int capacity)
    {
        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => _ = new BlocksBuffer(capacity));
        Assert.Equal("capacity", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(15)]
    public void AddToFull(uint offset)
    {
        uint seqNo = offset;
        uint minSeqNo = offset;
        uint maxSeqNo = offset;
        int count = 1;

        while (count < _buffer.Capacity)
        {
            _buffer.Add(CreateBlock(seqNo++));

            Assert.Equal(count++, _buffer.Count);
            Assert.False(_buffer.IsEmpty);
            Assert.False(_buffer.IsFull);
            Assert.Equal(minSeqNo, _buffer.MinSeqNo);
            Assert.Equal(maxSeqNo++, _buffer.MaxSeqNo);
        }

        _buffer.Add(CreateBlock(seqNo));

        Assert.Equal(count, _buffer.Count);
        Assert.False(_buffer.IsEmpty);
        Assert.True(_buffer.IsFull);
    }

    [Fact]
    public void DuplicateKey()
    {
        uint seqNo = 0;
        _buffer.Add(CreateBlock(++seqNo));
        _buffer.Add(CreateBlock(++seqNo));

        var ex = Assert.Throws<ArgumentException>(() => _buffer.Add(CreateBlock(seqNo)));
        Assert.Equal(
            "Duplicate sequence number '2'. " +
            $"Current range: [1..2], Count: 2/{_buffer.Capacity}. (Parameter 'blockData')",
            ex.Message
        );
    }

    [Theory]
    [InlineData(10, 12)]
    [InlineData(10, 9)]
    public void KeyGap(uint seqNo, uint otherSeqNo)
    {
        _buffer.Add(CreateBlock(seqNo));

        var ex = Assert.Throws<ArgumentOutOfRangeException>(() => _buffer.Add(CreateBlock(otherSeqNo)));
        Assert.Equal("blockData", ex.ParamName);
        Assert.Equal(
            $"Sequence number must be sequential. Expected: 11. (Parameter 'blockData')\n" +
            $"Actual value was {otherSeqNo}.",
            ex.Message
        );
    }

    [Fact]
    public void DropLast()
    {
        AddToFull(0);

        uint seqNo = _buffer.MaxSeqNo;
        uint minSeqNo = _buffer.MinSeqNo;
        uint maxSeqNo = _buffer.MaxSeqNo;

        for (int i = 0; i < _buffer.Capacity; i++)
        {
            _buffer.Add(CreateBlock(++seqNo));

            Assert.Equal(_buffer.Capacity, _buffer.Count);
            Assert.False(_buffer.IsEmpty);
            Assert.True(_buffer.IsFull);
            Assert.Equal(++minSeqNo, _buffer.MinSeqNo);
            Assert.Equal(++maxSeqNo, _buffer.MaxSeqNo);
        }
    }

    [Fact]
    public void TryGetValue()
    {
        uint minSeqNo = 10;

        AddToFull(minSeqNo);

        AssertNotExist(0);
        AssertNotExist(minSeqNo - 1);

        for (int i = 0; i < _buffer.Capacity; i++)
            AssertExist(minSeqNo + (uint)i);

        AssertNotExist(_buffer.MaxSeqNo + 1);
    }

    [Fact]
    public void TryGetValueAfterDropLast()
    {
        for (uint i = 0; i < 10; i++)
            _buffer.Add(CreateBlock(i));

        AssertExist(0);

        for (uint i = 10; i < 27; i++)
            _buffer.Add(CreateBlock(i));

        AssertNotExist(0);
        AssertExist(24);

        for (uint i = 27; i <= 35; i++)
            _buffer.Add(CreateBlock(i));

        AssertExist(24);
    }
    private void AssertNotExist(uint seqNo)
    {
        Assert.False(_buffer.ContainsKey(seqNo));
        Assert.False(_buffer.TryGetValue(seqNo, out BlockData? blockData));
        Assert.Null(blockData);
    }
    private void AssertExist(uint seqNo)
    {
        Assert.True(_buffer.ContainsKey(seqNo));
        Assert.True(_buffer.TryGetValue(seqNo, out BlockData? blockData));
        Assert.NotNull(blockData);
        Assert.Equal(seqNo, blockData.Block.Info.SeqNo);
    }
    private static BlockData CreateBlock(uint seqNo)
    {
        return new()
        {
            Id = new TonNodeBlockIdExt { SeqNo = seqNo },
            Proof = null!,
            Block = new()
            {
                Info = new()
                {
                    SeqNo = seqNo,
                    Shard = null!,
                    PrevRef = null!
                },
                ValueFlow = null!,
                StateUpdate = null!,
                Extra = null!
            }
        };
    }
}