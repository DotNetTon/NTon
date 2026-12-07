using NTon.Base.TLB.HashMaps;
using NTon.Utils;

namespace NTon.Tests.HashMaps;

public class SelectLabelTest
{
    private static HmKey _hmKey = new(BitsHelper.BitsInLong);

    [Fact]
    public void ZeroItems()
    {
        ArgumentException ex = Assert.Throws<ArgumentException>(() => HmLabel.Select([], ref _hmKey));
        Assert.Equal(
            "To select a Hashmap label, the key list cannot be empty. (Parameter 'keys')",
            ex.Message
        );
    }

    [Fact]
    public void ForkZeroKeyBits()
    {
        ArgumentException ex = Assert.Throws<ArgumentException>(() => HmLabel.Select([
            KeySlice.Empty,
            KeySlice.Empty
        ], ref _hmKey));

        Assert.Equal(
            "To select a Hashmap label, keys must have available bits. (Parameter 'keys')",
            ex.Message
        );
    }

    [Fact]
    public void LeafZeroKeyBits()
    {
        HmLabelShort label = Assert.IsType<HmLabelShort>(HmLabel.Select([
            KeySlice.Empty
        ], ref _hmKey));

        Assert.Equal(0, label.Length);
    }

    [Theory]
    [InlineData(59, false)]
    [InlineData(60, true)]
    [InlineData(61, true)]
    [InlineData(62, true)]
    [InlineData(63, true)]
    public void LeafShortKey(int skip, bool isShortLabel)
    {
        byte[] data = new byte[_hmKey.Bytes];
        data[0] |= 0b01000000;
        KeySlice keySlice = new(data, _hmKey.Bits);
        keySlice.SkipBits(skip);

        HmLabel label = HmLabel.Select([keySlice], ref _hmKey);

        if (isShortLabel)
            Assert.IsType<HmLabelShort>(label);
        else
            Assert.IsType<HmLabelSame>(label);

        Assert.Equal(_hmKey.Bits - skip, label.Length);
        Assert.Equal(label.Length, keySlice.BitsAvailable);
    }

    [Theory]
    [InlineData(0x00)]
    [InlineData(0xFF)]
    public void LeafSameBits(byte fillByte)
    {
        byte[] data = new byte[_hmKey.Bytes];
        data.AsSpan().Fill(fillByte);
        KeySlice keySlice = new(data, _hmKey.Bits);
        HmLabelSame label = Assert.IsType<HmLabelSame>(HmLabel.Select([keySlice], ref _hmKey));

        Assert.Equal(fillByte == 0xFF, label.Value);
        Assert.Equal(_hmKey.Bits, label.Length);
        Assert.Equal(label.Length, keySlice.BitsAvailable);
    }

    /// <summary>
    /// Start bits not the same, but will be ignored because it skipped.
    /// </summary>
    [Fact]
    public void LeafSkipFirstBits()
    {
        int skip = 2;
        HmKey newHmKey = new(_hmKey.Bits - skip);
        byte[] data = new byte[_hmKey.Bytes];
        data[0] |= 0b11000000;
        KeySlice keySlice = new(data, _hmKey.Bits);
        keySlice.SkipBits(skip);
        HmLabelSame label = Assert.IsType<HmLabelSame>(HmLabel.Select([keySlice], ref newHmKey));

        Assert.False(label.Value);
        Assert.Equal(_hmKey.Bits - skip, label.Length);
        Assert.Equal(label.Length, keySlice.BitsAvailable);
    }

    [Theory]
    [InlineData(0b01000000, 0)]
    [InlineData(0b00000011, 3)]
    public void LeafDifferentBits(byte value, int index)
    {
        byte[] data = new byte[_hmKey.Bytes];
        data[index] |= value;
        KeySlice keySlice = new(data, _hmKey.Bits);

        HmLabelLong label = Assert.IsType<HmLabelLong>(HmLabel.Select([keySlice], ref _hmKey));
        Assert.Equal(label.Length, keySlice.BitsAvailable);
    }

    [Theory]
    [InlineData(0b00000000, 0b00000001, 1, false)]
    [InlineData(0b00000000, 0b10000000, 8, true)]
    public void ForkLabelSame(byte firstKeyByte, byte secondKeyByte, int bitsLeft, bool labelValue)
    {
        byte[] data1 = new byte[_hmKey.Bytes];
        byte[] data2 = new byte[_hmKey.Bytes];
        data1.AsSpan().Fill((byte)(labelValue ? 0xFF : 0x00));
        data2.AsSpan().Fill((byte)(labelValue ? 0xFF : 0x00));
        data1[^1] = firstKeyByte;
        data2[^1] = secondKeyByte;

        KeySlice keySlice1 = new(data1, _hmKey.Bits);
        KeySlice keySlice2 = new(data2, _hmKey.Bits);
        HmLabelSame label = Assert.IsType<HmLabelSame>(HmLabel.Select([
            keySlice1,
            keySlice2
        ], ref _hmKey));
        Assert.Equal(labelValue, label.Value);
        Assert.Equal(_hmKey.Bits - bitsLeft, label.Length);
        Assert.Equal(bitsLeft, keySlice1.BitsAvailable);
        Assert.Equal(keySlice2.BitsAvailable, keySlice1.BitsAvailable);
    }

    [Theory]
    [InlineData(0b00111111, 0b01111111, 1, true)]
    [InlineData(0b00011111, 0b00111111, 2, true)]
    [InlineData(0b00001111, 0b00011111, 3, true)]
    [InlineData(0b00000111, 0b00001111, 4, true)]
    [InlineData(0b00000011, 0b00000111, 5, false)]
    public void ForkShortLabelBetterThanSame(byte firstKeyByte, byte secondKeyByte, int labelLength, bool isShortLabel)
    {
        byte[] data1 = [firstKeyByte, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF];
        byte[] data2 = [secondKeyByte, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF];
        KeySlice keySlice1 = new(data1, _hmKey.Bits);
        KeySlice keySlice2 = new(data2, _hmKey.Bits);
        HmLabel label = HmLabel.Select([
            keySlice1,
            keySlice2
        ], ref _hmKey);

        if (isShortLabel)
            Assert.IsType<HmLabelShort>(label);
        else
            Assert.IsType<HmLabelSame>(label);

        Assert.Equal(labelLength, label.Length);
        Assert.Equal(_hmKey.Bits - labelLength, keySlice1.BitsAvailable);
    }

    [Theory]
    [InlineData(0xE0, 0xE0, 56, false)]
    [InlineData(0b11100001, 0b11100000, 57, true)]
    [InlineData(0b10111111, 0b10011111, 62, true)]
    public void ForkShortLabelBetterThanLong(byte firstKeyByte, byte secondKeyByte, int bitsLeft, bool isShortLabel)
    {
        byte[] data1 = [firstKeyByte, 0b10111111, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF];
        byte[] data2 = [secondKeyByte, 0b00111111, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF];
        KeySlice keySlice1 = new(data1, _hmKey.Bits);
        KeySlice keySlice2 = new(data2, _hmKey.Bits);
        HmLabel label = HmLabel.Select([
            keySlice1,
            keySlice2
        ], ref _hmKey);

        if (isShortLabel)
            Assert.IsType<HmLabelShort>(label);
        else
            Assert.IsType<HmLabelLong>(label);

        Assert.Equal(_hmKey.Bits - bitsLeft, label.Length);
        Assert.Equal(bitsLeft, keySlice1.BitsAvailable);
        Assert.Equal(keySlice2.BitsAvailable, keySlice1.BitsAvailable);
    }

    [Fact]
    public void SameLabelUnaligned()
    {
        HmKey hmKey = new(8);
        int offset = 1;
        int bitsLeft = hmKey.Bits - offset;
        byte[] data = new byte[hmKey.Bytes];
        data.AsSpan().Fill(0xFF);

        KeySlice keySlice = new(data, hmKey.Bits);
        keySlice.SkipBits(offset);

        HmLabelSame label = Assert.IsType<HmLabelSame>(HmLabel.Select([
            keySlice
        ], ref hmKey));

        Assert.True(label.Value);
        Assert.Equal(bitsLeft, label.Length);
        Assert.Equal(bitsLeft, keySlice.BitsAvailable);
    }
}