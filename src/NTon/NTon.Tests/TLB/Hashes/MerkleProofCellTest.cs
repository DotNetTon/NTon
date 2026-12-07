using NTon.TLB.Cells.Bag;
using NTon.TLB.Cells.Exotic;

namespace NTon.Tests.CellsTest.Hashes;

public class MerkleProofCellTest
{
    [Fact]
    public void LevelZero()
    {
        BoC boc = BoC.FromBase64("te6ccgECBwEAAUcACUYDM/6kQBvOIJu/p/u/GJAmbG7gedrof+z7MenG5xdUB3IAFgEkEBHvVar///8RAgMEBQGgm8ephwAAAAAEAQJUJu0AAAABAP////8AAAAAAAAAAGaXdIQAACt7m/yugAAAK3ub/K6E5wIaiwAI8nMCVCbpAlQdVcQAAAAHAAAAAAAAAC4GKEgBAYMiZaFdjQuIhEPsF/3XVgJnh3ghvb9r7vnijUWe2wXaAAMoSAEBrZXIMZmWHjehYGxmdT0JWT4HkBHHQNVHGSi9ufuEC2sAFShIAQFVN5qkt/XYoOr7rt54YET3uoKq9CULU9uKZDdjCdPQFQAHAJgAACt7m+1sRAJUJuwCmwvQrOoLgGv4vaU5q7nTVDBOUav8knLl9cLeGFU+XbshO+9FVZyBecSIG2rcB96XCSmMD45d8ZcTvFLSiXZe");
        MerkleProofCell cell = (MerkleProofCell)boc.RootCells[0];
        Assert.Equal(0, cell.LevelMask.Mask);

        Assert.Equal(Hash.FromHex("E6FA675C5DC4B77A0FC289DB261947C2514C708EE7236140C44671EED8F5F8F7"), cell.GetHash());
        Assert.Equal(3, cell.GetDepth());

        Assert.Equal(Hash.FromHex("E6FA675C5DC4B77A0FC289DB261947C2514C708EE7236140C44671EED8F5F8F7"), cell.GetHash(1));
        Assert.Equal(3, cell.GetDepth(1));

        Assert.True(cell.Verify());
    }
}