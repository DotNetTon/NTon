using NTon.Base.TLB.BinaryTree;
using NTon.TLB.Cells;
using TLBUInt8 = NTon.Base.TLB.Integers.UInt8;

namespace NTon.Tests.TLBSchemas;

public class BinTreeTest
{
    private readonly BinTree<TLBUInt8> _binTree = [];

    [Fact]
    public void Empty()
    {
        Assert.Throws<InvalidOperationException>(() => _binTree.ToCell());
    }

    [Fact]
    public void OneItem()
    {
        _binTree.Add(0);

        Cell cell = _binTree.ToCell();

        AssertCell(cell, 9, 0, [0x00, 0x40]);
        Assert.True(_binTree.SequenceEqual(cell.Load<BinTree<TLBUInt8>>()));
    }

    [Fact]
    public void TwoItems()
    {
        _binTree.Add(0);
        _binTree.Add(1);

        Cell cell = _binTree.ToCell();

        AssertCell(cell, 1, 2, [0xC0]);
        AssertCell(cell.Refs[0], 9, 0, [0x00, 0x40]);
        AssertCell(cell.Refs[1], 9, 0, [0x00, 0xC0]);
        Assert.True(_binTree.SequenceEqual(cell.Load<BinTree<TLBUInt8>>()));
    }

    [Fact]
    public void ThreeItems()
    {
        _binTree.Add(0);
        _binTree.Add(1);
        _binTree.Add(2);

        Cell cell = _binTree.ToCell();

        AssertCell(cell, 1, 2, [0xC0]);
        AssertCell(cell.Refs[0], 1, 2, [0xC0]);
        AssertCell(cell.Refs[0].Refs[0], 9, 0, [0x00, 0x40]);
        AssertCell(cell.Refs[0].Refs[1], 9, 0, [0x00, 0xC0]);
        AssertCell(cell.Refs[1], 9, 0, [0x01, 0x40]);

        Assert.True(_binTree.SequenceEqual(cell.Load<BinTree<TLBUInt8>>()));
    }

    [Fact]
    public void FourItems()
    {
        _binTree.Add(0);
        _binTree.Add(1);
        _binTree.Add(2);
        _binTree.Add(3);

        Cell cell = _binTree.ToCell();

        AssertCell(cell, 1, 2, [0xC0]);
        AssertCell(cell.Refs[0], 1, 2, [0xC0]);
        AssertCell(cell.Refs[1], 1, 2, [0xC0]);
        AssertCell(cell.Refs[0].Refs[0], 9, 0, [0x00, 0x40]);
        AssertCell(cell.Refs[0].Refs[1], 9, 0, [0x00, 0xC0]);
        AssertCell(cell.Refs[1].Refs[0], 9, 0, [0x01, 0x40]);
        AssertCell(cell.Refs[1].Refs[1], 9, 0, [0x01, 0xC0]);

        Assert.True(_binTree.SequenceEqual(cell.Load<BinTree<TLBUInt8>>()));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(10)]
    [InlineData(255)]
    public void ByCount(byte count)
    {
        for (byte i = 0; i < count; i++)
            _binTree.Add(i);

        Cell cell = _binTree.ToCell();
        Assert.True(_binTree.SequenceEqual(cell.Load<BinTree<TLBUInt8>>()));
    }
    private static void AssertCell(Cell cell, int bitsCount, int refsCount, Span<byte> payload)
    {
        Assert.Equal(bitsCount, cell.BitsCount);
        Assert.Equal(refsCount, cell.Refs.Count);
        Assert.True(cell.Payload.Span.SequenceEqual(payload));
    }
}