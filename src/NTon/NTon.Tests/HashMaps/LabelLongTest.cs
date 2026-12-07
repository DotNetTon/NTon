using System.Security.Cryptography;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Tests.HashMaps;

public class LabelLongTest
{
    private static HmKey _hmKey = new(255);

    [Fact]
    public void Size()
    {
        Assert.Equal(2 + _hmKey.BitsCount, HmLabelLong.CalculateSize(0, ref _hmKey));
        Assert.Equal(3 + _hmKey.BitsCount, HmLabelLong.CalculateSize(1, ref _hmKey));
        Assert.Equal(10 + _hmKey.BitsCount, HmLabelLong.CalculateSize(8, ref _hmKey));
    }

    [Fact]
    public void Serialize()
    {
        byte[] bytes = RandomNumberGenerator.GetBytes(_hmKey.Bytes);
        bytes[^1] |= 0b00000001;

        KeySlice keySlice = new(bytes, _hmKey.Bits);
        HmLabelLong hmLabel = new(keySlice, ref _hmKey);
        Cell labelCell = hmLabel.ToCell();

        Assert.Equal(HmLabelLong.CalculateSize(_hmKey.Bits, ref _hmKey), labelCell.BitsCount);

        CellSlice slice = labelCell.BeginParse();
        CellBuilder keyBuilder = Cell.BeginCell();
        HmLabel label = HmLabel.Deserialize(ref slice, ref keyBuilder, ref _hmKey);
        Cell keyCell = keyBuilder.EndCell();

        Assert.IsType<HmLabelLong>(label);
        Assert.Equal(_hmKey.Bits, label.Length);
        Assert.Equal(_hmKey.Bits, keyCell.BitsCount);
        Assert.Equal(bytes, keyCell.Payload);
        Assert.Equal(0, slice.BitsAvailable);
        Assert.Equal(labelCell, label.ToCell());
    }
}