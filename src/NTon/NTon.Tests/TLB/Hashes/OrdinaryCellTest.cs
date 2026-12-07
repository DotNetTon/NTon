using NTon.TLB.Cells;

namespace NTon.Tests.CellsTest.Hashes;

public class OrdinaryCellTest
{
    [Fact]
    public void EmptyCell()
    {
        Hash hash = Hash.FromHex("96A296D224F285C67BEE93C30F8A309157F0DAA35DC5B87E410B78630A09CFC7");

        Assert.Equal(hash, Cell.Empty.GetHash());
    }

    [Fact]
    public void WithoutReferences()
    {
        Hash hash = Hash.FromHex("57b520dbcb9d135863fc33963cde9f6db2ded1430d88056810a2c9434a3860f9");
        Cell cell = new(new byte[] { 0x00, 0x00, 0x00, 0x0F });

        Assert.Equal(hash, cell.GetHash());
    }

    [Fact]
    public void WithReferences()
    {
        Hash hash = Hash.FromHex("f345277cc6cfa747f001367e1e873dcfa8a936b8492431248b7a3eeafa8030e7");
        Cell refCell = new(new byte[] { 0x00, 0x00, 0x00, 0x0F });
        Cell rootCell = new(new byte[] { 0x00, 0x00, 0x0b }, new[] { refCell, refCell });

        Assert.Equal(hash, rootCell.GetHash());
    }

    [Fact]
    public void DeepReferences()
    {
        Hash hash = Hash.FromHex("593CA12B3559C76AD372841357A6728DA8984D69C289869E7DD5CFBD4ACE449A");
        Cell cell = new(new byte[] { 0xC0 }, new Cell[] {
            new(new byte[] { 0x0A, 0xAA, 0xAA }, []),
            new(new byte[] { 0xFF }, new Cell[] {
                new(new byte[] { 0x0A, 0xAA, 0xAA })
            }, 7)
        }, 1);

        Assert.Equal(2, cell.GetDepth());
        Assert.Equal(0, cell.Refs[0].GetDepth());
        Assert.Equal(1, cell.Refs[1].GetDepth());
        Assert.Equal(0, cell.Refs[1].Refs[0].GetDepth());
        Assert.Equal(hash, cell.GetHash());

        hash = Hash.FromHex("8023F0E018C85551B165E6856F8B135EE7AB2DDF9B4FCE67D7F90D0C5F91E162");
        Assert.Equal(hash, cell.Refs[0].GetHash());
        Assert.Equal(hash, cell.Refs[1].Refs[0].GetHash());

        hash = Hash.FromHex("22BDAA80A4E71E23A101FDB7C3284FF7EFBB29927FA24FDDD73996B850D01CC1");
        Assert.Equal(hash, cell.Refs[1].GetHash());
    }
}