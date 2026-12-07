using NTon.TLB.Cells.Bag;
using NTon.TLB.Cells.Exotic;

namespace NTon.Tests.CellsTest.Hashes;

public class PrunedCellTest
{
    [Fact]
    public void LevelOne()
    {
        BoC boc = BoC.FromBase64("te6ccgEBAQEAJgAoSAEBVTeapLf12KDq+67eeGBE97qCqvQlC1PbimQ3YwnT0BUABw==");
        PrunedCell cell = (PrunedCell)boc.RootCells[0];
        Assert.Equal(1, cell.LevelMask.Mask);

        Assert.Equal(Hash.FromHex("55379AA4B7F5D8A0EAFBAEDE786044F7BA82AAF4250B53DB8A64376309D3D015"), cell.GetHash());
        Assert.Equal(7, cell.GetDepth());

        Assert.Equal(Hash.FromHex("4DCEB43BAE0AEAD65C898739BBD1C882BD23AC9A3712C09C3CF27F2F5426542E"), cell.GetHash(1));
        Assert.Equal(0, cell.GetDepth(1));

        Assert.Equal(Hash.FromHex("4DCEB43BAE0AEAD65C898739BBD1C882BD23AC9A3712C09C3CF27F2F5426542E"), cell.GetHash(2));
        Assert.Equal(0, cell.GetDepth(2));
    }
}