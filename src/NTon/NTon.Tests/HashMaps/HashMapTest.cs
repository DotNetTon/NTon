using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using TLBUInt8 = NTon.Base.TLB.Integers.UInt8;
using TLBUInt16 = NTon.Base.TLB.Integers.UInt16;

namespace NTon.Tests.HashMaps;

public class HashMapTest
{
    [Fact]
    public void SerializeEmpty()
    {
        HashMap<TLBUInt8, TLBUInt16> originHashmap = new(TLBUInt8.BitsCount);

        CellBuilderException ex = Assert.Throws<CellBuilderException>(() => originHashmap.ToCell());
        Assert.Equal("Can't serialize empty hashmap.", ex.Message);
    }
}