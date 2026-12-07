using NTon.Base.TLB.HashMaps;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Tests.HashMaps;

public class LabelSameTest
{
    private static HmKey _hmKey = new(255);

    [Fact]
    public void Size()
    {
        Assert.Equal(3 + _hmKey.BitsCount, HmLabelSame.CalculateSize(ref _hmKey));
    }

    [Fact]
    public void Serialize()
    {
        Span<byte> data = stackalloc byte[_hmKey.Bytes];
        data.Fill(0xFF);

        HmLabelSame hmLabel = new(true, _hmKey.Bits, ref _hmKey);
        Cell labelCell = hmLabel.ToCell();

        Assert.True(hmLabel.Value);
        Assert.Equal(HmLabelSame.CalculateSize(ref _hmKey), labelCell.BitsCount);

        CellSlice slice = labelCell.BeginParse();
        CellBuilder keyBuilder = Cell.BeginCell();
        HmLabel label = HmLabel.Deserialize(ref slice, ref keyBuilder, ref _hmKey);
        Cell keyCell = keyBuilder.EndCell();

        hmLabel = Assert.IsType<HmLabelSame>(label);
        Assert.True(hmLabel.Value);
        Assert.Equal(_hmKey.Bits, label.Length);
        Assert.Equal(_hmKey.Bits, keyCell.BitsCount);
        Assert.Equal(data, keyCell.Payload.Span);
        Assert.Equal(0, slice.BitsAvailable);
        Assert.Equal(labelCell, label.ToCell());
    }
}