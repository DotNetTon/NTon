using NTon.TLB.Cells;
using NTon.TLB.Cells.Exotic;

namespace NTon.Tests.CellsTest.Hashes;

public class LibraryCellTest
{
    [Fact]
    public void GetHash()
    {
        LibraryCell cell = new(
            Convert.FromHexString("02BA2918C8947E9B25AF9AC1B883357754173E5812F807A3D6E642A14709595395"),
            ReadOnlySpan<Cell>.Empty,
            264
        );

        Assert.Equal(Hash.FromHex("8D28EA421B77E805FEA52ACF335296499F03AEC8E9FD21DDB5F2564AA65C48DE"), cell.GetHash());
        Assert.Equal(0, cell.GetDepth());
        Assert.Equal(Hash.FromHex("BA2918C8947E9B25AF9AC1B883357754173E5812F807A3D6E642A14709595395"), cell.GetLibraryHash());
    }

    [Fact]
    public void FromCell()
    {
        Cell cell = new(
            Convert.FromHexString("02BA2918C8947E9B25AF9AC1B883357754173E5812F807A3D6E642A14709595395"),
            ReadOnlySpan<Cell>.Empty,
            264
        );

        LibraryCell libraryCell = LibraryCell.FromCell(cell);

        Assert.Equal(Hash.FromHex("B584D33B8BE3C0A6C45697B59FC442102BCFF87503779FD25EAB93349109B286"), libraryCell.GetHash());
        Assert.Equal(Hash.FromHex("BBFDF2F9FC27BDE3D200455B26469731D05641FBDF160685825AE5A01CF1E3B8"), libraryCell.GetLibraryHash());
    }
}