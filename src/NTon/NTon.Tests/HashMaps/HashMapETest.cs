using System.Text.Json;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;
using TLBUInt8 = NTon.Base.TLB.Integers.UInt8;
using TLBUInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.Tests.HashMaps;

public class HashMapETest
{
    [Theory]
    [InlineData("[]", "40", 1, "90AEC8965AFABB16EBC3CB9B408EBAE71B618D78788BC80D09843593CAC98DA4")]
    [InlineData("[[0,169]]", "D00153", 23, "378F80CC020B5060585DB90193C85A5D0F28D1E863A410A2C66D944FF15991C6")]
    [InlineData("[[255,169]]", "F00153", 23, "0B6C105024E0012197FFD783394CDF10D76451FE25554D1633755A248A27BBF1")]
    [InlineData("[[1,169]]", "A00402A6", 30, "8F61ECEB98F7B046A4FBB00AE9DF076E6CB32371824DE56B8FD5C42CFAF152A9")]
    [InlineData("[[0,169],[255,123]]", "20", 2, "B57742C6DD3581B5E669333BE2B5A2E9342452E49D414C0B7FCEA6320477BF15")]
    [InlineData("[[0,169],[1,169],[255,169]]", "20", 2, "470D4575ABAB4DB8FAA4AA27C02D7C039C7CEB414A0136CFA3446867DD442F91")]
    public void Serialize(string rows, string payload, int bitsCount, string hash)
    {
        ushort[][] data = JsonSerializer.Deserialize<ushort[][]>(rows)!;
        HashMapE<TLBUInt8, TLBUInt16> originHashmap = new(TLBUInt8.BitsCount);

        foreach (ushort[] row in data)
        {
            TLBUInt8 key = new((byte)row[0]);
            TLBUInt16 value = new(row[1]);

            originHashmap.Add(key, value);
        }

        AssertHashMap(originHashmap, bitsCount, payload, hash);
    }

    [Fact]
    public void Sorting()
    {
        int keySize = 13;
        HashMapE<TLBUInt16, TLBUInt16> originHashmap = new(keySize)
        {
            { new TLBUInt16(255, keySize), 169 },
            { new TLBUInt16(0, keySize), 170 },
            { new TLBUInt16(1, keySize), 171 }
        };

        AssertHashMap(originHashmap, 7, "CB", "3ACCB8462F222935FCD0A6F6F7C6EFD67C7F097D1FD57FD190B4396678E6C30E");
    }

    [Fact]
    public void DocDeserialize()
    {
        Cell cell = new(new byte[] { 0b11000000 }, new Cell[] {
            new(new byte[] { 0b00100000 }, new Cell[] {
                new(new byte[] { 0b10010011 }, new Cell[] {
                    new(new byte[] { 0b10100000, 0b10000001, 0b10000100, 0b11000000 }, [], 25),
                    new(new byte[] { 0b10100000, 0b10000000, 0b00110111, 0b11000000 }, [], 25)
                }, 7),
                new(new byte[] { 0b10111000, 0b00000000, 0b00110000, 0b10011000 }, [], 28)
            }, 2)
        }, 1);
        Dictionary<TLBUInt8, TLBUInt16> compare = new()
        {
            { 1, 777 },
            { 17, 111 },
            { 128, 777 }
        };

        CellSlice slice = cell.BeginParse();
        HashMapE<TLBUInt8, TLBUInt16> hashmap = new(ref slice, TLBUInt8.BitsCount);
        slice.EndParse();

        Assert.Equal(3, hashmap.Count);

        using var enumerator = hashmap.GetEnumerator();

        foreach (KeyValuePair<TLBUInt8, TLBUInt16> row in compare)
        {
            enumerator.MoveNext();

            Assert.Equal(row.Value, enumerator.Current.Value);
        }
    }
    private static void AssertHashMap<TKey, TValue>(
        HashMapE<TKey, TValue> originHashmap,
        int bitsCount,
        string payload,
        string hash
    )
        where TKey : IDeserializableTLBSchema<TKey>
        where TValue : IDeserializableTLBSchema<TValue>
    {
        HashMapE<TKey, TValue> newHashmap = new(originHashmap.KeyInfo.Bits);
        Cell cell = originHashmap.ToCell();

        Assert.Equal(1, cell.BitsCount);

        CellSlice slice = cell.BeginParse();
        newHashmap.Deserialize(ref slice);
        slice.EndParse();

        if (originHashmap.Count > 0)
        {
            Assert.Equal(1, cell.Refs.Count);
            cell = cell.Refs[0];
        }
        else
        {
            Assert.Equal(0, cell.Refs.Count);
        }

        Assert.Equal(bitsCount, cell.BitsCount);
        Assert.Equal(payload, Convert.ToHexString(cell.Payload.Span));
        Assert.Equal(hash, cell.GetHash().ToString(BytesEncoding.Hex));
        Assert.True(newHashmap.IsReadOnly);
        Assert.Equal(originHashmap.Count, newHashmap.Count);

        foreach (KeyValuePair<TKey, TValue> row in originHashmap)
        {
            Assert.True(newHashmap.TryGetValue(row.Key, out TValue? value));
            Assert.Equal(row.Value, value);
        }
    }
}