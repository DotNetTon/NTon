using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Tests;

public class HashTest
{
    [Fact]
    public void Constraints()
    {
        ArgumentException ex1 = Assert.Throws<ArgumentException>(() => new Hash([]));
        Assert.Equal($"Must have {Hash.BytesSize} bytes. Was 0 bytes. (Parameter 'Bytes')", ex1.Message);

        ex1 = Assert.Throws<ArgumentException>(() => new Hash(new byte[1]));
        Assert.Equal($"Must have {Hash.BytesSize} bytes. Was 1 bytes. (Parameter 'Bytes')", ex1.Message);

        ex1 = Assert.Throws<ArgumentException>(() => new Hash(new byte[Hash.BytesSize - 1]));
        Assert.Equal($"Must have {Hash.BytesSize} bytes. Was 31 bytes. (Parameter 'Bytes')", ex1.Message);

        ex1 = Assert.Throws<ArgumentException>(() => new Hash(new byte[Hash.BytesSize + 1]));
        Assert.Equal($"Must have {Hash.BytesSize} bytes. Was 33 bytes. (Parameter 'Bytes')", ex1.Message);
    }

    [Fact]
    public void HashEquals()
    {
        byte[] data1 = new byte[Hash.BytesSize];
        byte[] data2 = new byte[Hash.BytesSize];

        for (int i = 0; i < Hash.BytesSize; i++)
            data1[i] = data2[i] = (byte)i;

        Hash hash1 = new(data1);
        Hash hash2 = new(data2);

        Assert.Equal(hash1, hash2);
        Assert.Equal(hash1, hash1);
        Assert.Equal(hash2, hash2);
        Assert.Equal(new(data1), hash1);
        Assert.Equal(new(data2), hash2);
    }

    [Fact]
    public void HashNotEquals()
    {
        byte[] data1 = new byte[Hash.BytesSize];
        byte[] data2 = new byte[Hash.BytesSize];

        for (int i = 0; i < Hash.BytesSize; i++)
        {
            data1[i] = (byte)i;
            data2[i] = (byte)(Hash.BytesSize - i);
        }

        Hash hash1 = new(data1);
        Hash hash2 = new(data2);

        Assert.NotEqual(hash1, hash2);
        Assert.Equal(hash1, hash1);
        Assert.Equal(hash2, hash2);
        Assert.Equal(new(data1), hash1);
        Assert.Equal(new(data2), hash2);
    }

    [Fact]
    public void HashCode()
    {
        byte[] data1 = new byte[Hash.BytesSize];
        byte[] data2 = new byte[Hash.BytesSize];

        data1[^1] = 1;
        data2[^1] = 2;

        Hash hash1 = new(data1);
        Hash hash2 = new(data2);

        Assert.Equal(hash1.GetHashCode(), hash2.GetHashCode());
        Assert.NotEqual(hash1, hash2);
    }

    [Fact]
    public void Collections()
    {
        byte[] data1 = new byte[Hash.BytesSize];
        byte[] data2 = new byte[Hash.BytesSize];

        for (int i = 0; i < Hash.BytesSize; i++)
        {
            data1[i] = (byte)i;
            data2[i] = (byte)(Hash.BytesSize - i);
        }

        Hash hash1 = new(data1);
        Hash hash2 = new(data2);

        HashSet<Hash> hashes = [];

        Assert.True(hashes.Add(hash1));
        Assert.True(hashes.Add(hash2));
        Assert.False(hashes.Add(hash1));
        Assert.False(hashes.Add(hash2));
        Assert.False(hashes.Add(new(data1)));
        Assert.False(hashes.Add(new(data2)));
    }

    [Fact]
    public void CellSchema()
    {
        Hash hash = Hash.CreateRandom();
        Cell cell = hash.ToCell();

        Assert.Equal(hash.Bytes, cell.Payload);

        CellSlice slice = cell.BeginParse();
        Hash readHash = new(ref slice);

        Assert.Equal(hash, readHash);
        Assert.Equal(0, slice.BitsAvailable);

        slice = cell.BeginParse();
        readHash = slice.Load<Hash>();

        Assert.Equal(hash, readHash);
        Assert.Equal(0, slice.BitsAvailable);
    }

    [Theory]
    [InlineData(
        "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF",
        "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF",
        "0000000000000000000000000000000000000000000000000000000000000000"
    )]
    [InlineData(
        "0000000000000000000000000000000000000000000000000000000000000000",
        "1234567890ABCDEF1234567890ABCDEF1234567890ABCDEF1234567890ABCDEF",
        "1234567890ABCDEF1234567890ABCDEF1234567890ABCDEF1234567890ABCDEF"
    )]
    [InlineData(
        "DEADBEEF00000000000000000000000000000000000000000000000000000000",
        "CAFEBABEFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF",
        "14530451FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF"
    )]
    [InlineData(
        "A1A2A3A4A5A6A7A8A9AAABACADAEAFB0A1A2A3A4A5A6A7A8A9AAABACADAEAFB0",
        "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF",
        "5E5D5C5B5A595857565554535251504F5E5D5C5B5A595857565554535251504F"
    )]
    [InlineData(
        "00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF",
        "FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00",
        "FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF"
    )]
    public void Xor(string hexA, string hexB, string expectedHex)
    {
        Hash a = Hash.FromHex(hexA);
        Hash b = Hash.FromHex(hexB);
        Hash result1 = a ^ b;
        Hash result2 = b ^ a;
        Hash result3 = result1 ^ b;

        Assert.Equal(expectedHex, result1.ToString(Utils.BytesEncoding.Hex));
        Assert.Equal(expectedHex, result2.ToString(Utils.BytesEncoding.Hex));
        Assert.Equal(hexA, result3.ToString(Utils.BytesEncoding.Hex));
    }

    [Fact]
    public void CompareTo()
    {
        Hash a = Hash.FromHex("00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF");
        Hash b = Hash.FromHex("FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00");

        Assert.True(a.CompareTo(b) < 0);
        Assert.True(b.CompareTo(a) > 0);
        Assert.Equal(0, a.CompareTo(a));
    }

    [Fact]
    public void Comparison()
    {
        Hash a = Hash.FromHex("00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF");
        Hash b = Hash.FromHex("FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00");
        Hash bCopy = Hash.FromHex("FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00FF00");

        Assert.True(a < b);
        Assert.True(b > a);
        Assert.True(a <= b);
        Assert.True(b >= a);
        Assert.False(a > b);
        Assert.False(b < a);
        Assert.False(a >= b);
        Assert.False(b <= a);
        Assert.True(b == bCopy);
        Assert.True(b != a);
        Assert.True(b <= bCopy);
        Assert.True(b >= bCopy);
    }
}