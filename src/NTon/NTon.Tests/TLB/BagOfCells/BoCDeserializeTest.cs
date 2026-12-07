using NTon.TLB.Cells;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.Tests.CellsTest.BagOfCells;

public class BoCDeserializeTest
{
    [Fact]
    public void SmallData()
    {
        BoCException ex = Assert.Throws<BoCException>(() => new BoC(new byte[10]));
        Assert.Equal("At least 11 bytes of data are required.", ex.Message);
    }

    [Fact]
    public void InvalidOpCode()
    {
        byte[] data = [0xb4, 0xee, 0x9c, 0x72, 0x01, 0x01, 0x03, 0x01, 0x00, 0x0e, 0x00];
        BoCException ex = Assert.Throws<BoCException>(() => new BoC(data));
        Assert.Equal(
            $"Invalid prefix: 0x{BoC.OpCode.ToHex()} expected, actual 0x{0x729CEEB4.ToHex()}.",
            ex.Message
        );
    }

    [Fact]
    public void CacheBitsWithoutIndex()
    {
        byte[] data = [0xb5, 0xee, 0x9c, 0x72, 0x21, 0x01, 0x03, 0x01, 0x00, 0x0e, 0x00];
        ArgumentException ex = Assert.Throws<ArgumentException>(() => new BoC(data));
        Assert.Equal("Flag can't be set without False flag. (Parameter 'HasCacheBits')", ex.Message);
    }

    [Fact]
    public void CrcHashInvalid()
    {
        byte[] data = [0xb5, 0xee, 0x9c, 0x72, 0x41, 0x01, 0x01, 0x01, 0x00, 0x01, 0x00, 0x01, 0x02, 0x03];
        BoCException ex = Assert.Throws<BoCException>(() => new BoC(data));
        Assert.Equal(
            $"CRC32C hash 0x{0x7FF1B2A8.ToHex()} does not match expected hash 0x{0x03020100.ToHex()}.",
            ex.Message
        );
    }

    [Fact]
    public void FlagsNonZero()
    {
        byte[] data = [0xb5, 0xee, 0x9c, 0x72, 0x19, 0x01, 0x03, 0x01, 0x00, 0x0e, 0x00];
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => new BoC(data));
        Assert.Equal(
            "Flags ('24') must be equal to '0'. (Parameter 'Flags')" +
            Environment.NewLine +
            "Actual value was 24.",
            ex.Message
        );
    }

    [Fact]
    public void CellNumSizeBytesOverflow()
    {
        byte[] data = [0xb5, 0xee, 0x9c, 0x72, 0x07, 0x01, 0x03, 0x01, 0x00, 0x0e, 0x00];
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => new BoC(data));
        Assert.Equal(
            "CellNumSizeBytes ('7') must be less than or equal to '4'. (Parameter 'CellNumSizeBytes')" +
            Environment.NewLine +
            "Actual value was 7.",
            ex.Message
        );
    }

    [Fact]
    public void DataSizeBytesOverflow()
    {
        byte[] data = [0xb5, 0xee, 0x9c, 0x72, 0x01, 0x0A, 0x03, 0x01, 0x00, 0x0e, 0x00];
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => new BoC(data));
        Assert.Equal(
            "DataSizeBytes ('10') must be less than or equal to '8'. (Parameter 'DataSizeBytes')" +
            Environment.NewLine +
            "Actual value was 10.",
            ex.Message
        );
    }

    [Fact]
    public void NumberOfRootCellsZero()
    {
        byte[] data = [0xb5, 0xee, 0x9c, 0x72, 0x01, 0x01, 0x00, 0x00, 0x00, 0x0e, 0x00];
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => new BoC(data));
        Assert.Equal(
            "NumberOfRootCells ('0') must be greater than or equal to '1'. (Parameter 'NumberOfRootCells')" +
            Environment.NewLine +
            "Actual value was 0.",
            ex.Message
        );
    }

    [Fact]
    public void AbsentNonZero()
    {
        byte[] data = [0xb5, 0xee, 0x9c, 0x72, 0x01, 0x01, 0x03, 0x01, 0xFF, 0x0e, 0x00];
        ArgumentOutOfRangeException ex = Assert.Throws<ArgumentOutOfRangeException>(() => new BoC(data));
        Assert.Equal(
            "Absent ('255') must be equal to '0'. (Parameter 'Absent')" +
            Environment.NewLine +
            "Actual value was 255.",
            ex.Message
        );
    }

    [Fact]
    public void CrcHashCorrect()
    {
        BoC boc = BoC.FromHex("B5EE9C7241010301000E000201C002010101FF0200060AAAAA50D7F591");

        Assert.False(boc.HasIndex);
        Assert.True(boc.HasCrc32C);
        Assert.False(boc.HasCacheBits);
        Assert.Equal(0, boc.Flags);
        Assert.Equal(1, boc.CellNumSizeBytes);
        Assert.Equal(1, boc.DataSizeBytes);
        Assert.Equal(1, boc.NumberOfRootCells);
        Assert.Equal(0, boc.Absent);
        Assert.Equal(3, boc.NumberOfCells);
        Assert.Equal(14, boc.DataLength);
        Assert.Single(boc.RootCells);
    }

    [Fact]
    public void DocTest()
    {
        BoC boc = BoC.FromHex("B5EE9C7201010301000E000201C002010101FF0200060AAAAA");

        Assert.False(boc.HasIndex);
        Assert.False(boc.HasCrc32C);
        Assert.False(boc.HasCacheBits);
        Assert.Equal(0, boc.Flags);
        Assert.Equal(1, boc.CellNumSizeBytes);
        Assert.Equal(1, boc.DataSizeBytes);
        Assert.Equal(1, boc.NumberOfRootCells);
        Assert.Equal(0, boc.Absent);
        Assert.Equal(3, boc.NumberOfCells);
        Assert.Equal(14, boc.DataLength);
        Assert.Single(boc.RootCells);

        Cell cell = boc.RootCells[0];
        Assert.Equal(2, cell.Refs.Count);
        Assert.False(cell.IsExotic);
        Assert.False(cell.HasHashes);
        Assert.Equal(0, cell.LevelMask.Mask);
        Assert.True(cell.IsAugmented);
        Assert.Equal(1, cell.BitsCount);
        Assert.Equal(new byte[] { 0xC0 }, cell.Payload);

        Cell ref1 = cell.Refs[0];
        Cell ref2 = cell.Refs[1];

        Assert.Equal(0, ref1.Refs.Count);
        Assert.False(ref1.IsExotic);
        Assert.False(ref1.HasHashes);
        Assert.Equal(0, ref1.LevelMask.Mask);
        Assert.False(ref1.IsAugmented);
        Assert.Equal(24, ref1.BitsCount);
        Assert.Equal(new byte[] { 0x0A, 0xAA, 0xAA }, ref1.Payload);

        Assert.Equal(1, ref2.Refs.Count);
        Assert.False(ref2.IsExotic);
        Assert.False(ref2.HasHashes);
        Assert.Equal(0, ref2.LevelMask.Mask);
        Assert.True(ref2.IsAugmented);
        Assert.Equal(7, ref2.BitsCount);
        Assert.Equal(new byte[] { 0xFF }, ref2.Payload);
    }

    [Fact]
    public void Test2()
    {
        BoC boc = BoC.FromBase64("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");

        Assert.False(boc.HasIndex);
        Assert.False(boc.HasCrc32C);
        Assert.False(boc.HasCacheBits);
        Assert.Equal(0, boc.Flags);
        Assert.Equal(1, boc.CellNumSizeBytes);
        Assert.Equal(2, boc.DataSizeBytes);
        Assert.Equal(3, boc.NumberOfRootCells);
        Assert.Equal(0, boc.Absent);
        Assert.Equal(50, boc.NumberOfCells);
        Assert.Equal(2584, boc.DataLength);
        Assert.Equal(3, boc.RootCells.Count);
    }

    [Fact]
    public void Test3()
    {
        string dataBase64 = "te6cckEBBQEAyQAC1a++lUzxwCjQKzzt+RXVUkny/K1UgI20+5HHUJZ3NzzPgBbumyvWQKh+MNgNZuNXEVrgnvxKwmGV8sMSbRT\r\n6GW2Z8AKH4Zoy94hOTDjVwcS+LXdnMBc1W1GSwer8+8a4wUQ2eAAAAADGc0n1AQIBAwDAAwASdG9uY2VudGVyAUOgH3XAg2BYg9\r\nofsUnfYHN48ButXpQ+GIQehKw1zgu7SH/QBABGrQHLR5Y1aO0b/jhc26yyJoLswQxV1mh0FgYAjq2Dl5VRoQBD2Qwk";
        BoC boc = BoC.FromBase64(dataBase64);

        Assert.Single(boc.RootCells);

        Cell root = boc.RootCells[0];
        Cell cell = root; // 02d5 afbe95..7349f5 0102

        Assert.Equal(
            Convert.FromHexString("AFBE954CF1C028D02B3CEDF915D55249F2FCAD54808DB4FB91C7509677373CCF8016EE9B2BD640A87E30D80D66E357115AE09EFC4AC26195F2C3126D14FA196D99F00287E19A32F7884E4C38D5C1C4BE2D77673017355B5192C1EAFCFBC6B8C144367800000000C67349F5"),
            cell.Payload);
        Assert.True(cell.IsAugmented);
        Assert.Equal(214 * 4 - 1, cell.BitsCount); // length 0xD5=213 is odd so it's augmented, last byte 0xF5=0b1111_0101, so last 1 bit is not used
        Assert.Equal(2, cell.Refs.Count);

        cell = root.Refs[0]; // 0103 00c0 03
        Assert.Equal(
            Convert.FromHexString("00C0"), // replaced trailing _ with 0
            cell.Payload);
        Assert.True(cell.IsAugmented);
        Assert.Equal(4 * 4 - 7, cell.BitsCount); // length 0x03=3 is odd so it's augmented, last byte 0xC0=0b1100_0000, so last 7 bits are not used
        Assert.Equal(1, cell.Refs.Count);

        cell = root.Refs[1]; // 0012 746f6e63656e746572
        Assert.Equal(
            Convert.FromHexString("746F6E63656E746572"),
            cell.Payload);
        Assert.False(cell.IsAugmented);
        Assert.Equal(18 * 4, cell.BitsCount); // length 0x12=18 is even - not augmented
        Assert.Equal(0, cell.Refs.Count);

        cell = root.Refs[0].Refs[0]; // 0143 a01f75c083605883da1fb149df607378f01bad5e943e18841e84ac35ce0bbb487fd0 04
        Assert.Equal(
            Convert.FromHexString("A01F75C083605883DA1FB149DF607378F01BAD5E943E18841E84AC35CE0BBB487FD0"), // replaced trailing _ with 0
            cell.Payload);
        Assert.True(cell.IsAugmented);
        Assert.Equal(68 * 4 - 5, cell.BitsCount); // lenth 0x43=67 is odd so it's augmented, last byte 0xD0=0b1101_0000, so last 5 bits are not used
        Assert.Equal(1, cell.Refs.Count);

        cell = root.Refs[0].Refs[0].Refs[0]; // 0046 ad01cb47963568ed1bfe385cdbacb22682ecc10c55d668741606008ead83979551a100
        Assert.Equal(
            Convert.FromHexString("AD01CB47963568ED1BFE385CDBACB22682ECC10C55D668741606008EAD83979551A100"),
            cell.Payload);
        Assert.False(cell.IsAugmented);
        Assert.Equal(70 * 4, cell.BitsCount); // length 0x46=70 is even - not augmented
        Assert.Equal(0, cell.Refs.Count);
    }
}