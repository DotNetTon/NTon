using System.Security.Cryptography;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Tests.HashMaps;

public class LabelShortTest
{
    private static HmKey _hmKey = new(255);

    [Fact]
    public void Size()
    {
        Assert.Equal(2, HmLabelShort.CalculateSize(0));
        Assert.Equal(4, HmLabelShort.CalculateSize(1));
        Assert.Equal(18, HmLabelShort.CalculateSize(8));
    }

    [Fact]
    public void Serialize()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(_hmKey.Bytes);
        bytes[^1] |= 0b00000001;

        KeySlice keySlice = new(bytes, _hmKey.Bits);
        HmLabelShort hmLabel = new(keySlice, ref _hmKey);
        Cell labelCell = hmLabel.ToCell();

        Assert.Equal(HmLabelShort.CalculateSize(_hmKey.Bits), labelCell.BitsCount);

        CellSlice slice = labelCell.BeginParse();
        CellBuilder keyBuilder = Cell.BeginCell();
        HmLabel label = HmLabel.Deserialize(ref slice, ref keyBuilder, ref _hmKey);
        Cell keyCell = keyBuilder.EndCell();

        Assert.IsType<HmLabelShort>(label);
        Assert.Equal(_hmKey.Bits, label.Length);
        Assert.Equal(_hmKey.Bits, keyCell.BitsCount);
        Assert.Equal(bytes, keyCell.Payload);
        Assert.Equal(0, slice.BitsAvailable);
        Assert.Equal(labelCell, label.ToCell());
    }
}