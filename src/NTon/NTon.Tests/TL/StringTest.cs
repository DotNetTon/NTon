using System.Text;
using NTon.TL;

namespace NTon.Tests.TL;

public class StringTest
{
    [Fact]
    public void Short()
    {
        string stringValue = "a";
        byte value = 0x61;
        int arraySizeLength = 1;
        int padding = 2;
        int allocateLength = 1;
        byte[] bytes = new byte[allocateLength + arraySizeLength + padding];
        byte[] compare = [(byte)allocateLength, value, 0x00, 0x00];
        TLWriter writer = new(bytes);

        writer.Write(stringValue, Encoding.UTF8);
        writer.EndWrite();

        Assert.Equal(bytes.Length, writer.Position);
        Assert.True(bytes.SequenceEqual(compare));

        TLReader reader = new(bytes);
        string readed = reader.ReadString(Encoding.UTF8);
        reader.EndRead();

        Assert.Equal(bytes.Length, reader.Position);
        Assert.Equal(stringValue, readed);
    }

    [Fact]
    public void Long()
    {
        byte value = 0x61;
        int arraySizeLength = 4;
        int padding = 2;
        int allocateLength = 254;
        string stringValue = new('a', allocateLength);
        byte[] bytes = new byte[allocateLength + arraySizeLength + padding];
        byte[] compare = new byte[bytes.Length];
        TLWriter writer = new(bytes);

        writer.Write(stringValue, Encoding.UTF8);
        writer.EndWrite();

        for (int i = arraySizeLength; i < compare.Length - padding; i++)
            compare[i] = value;

        compare[0] = 0xFE;
        compare[1] = (byte)allocateLength;

        Assert.Equal(bytes.Length, writer.Position);
        Assert.True(bytes.SequenceEqual(compare));

        TLReader reader = new(bytes);
        string readed = reader.ReadString(Encoding.UTF8);
        reader.EndRead();

        Assert.Equal(bytes.Length, reader.Position);
        Assert.Equal(stringValue, readed);
    }

    [Fact]
    public void Multibyte()
    {
        string stringValue = "\u1F60";
        int arraySizeLength = 1;
        int allocateLength = Encoding.UTF8.GetByteCount(stringValue);
        byte[] bytes = new byte[allocateLength + arraySizeLength];
        byte[] compare = [(byte)allocateLength, 0xE1, 0xBD, 0xA0];
        TLWriter writer = new(bytes);

        writer.Write(stringValue, Encoding.UTF8);
        writer.EndWrite();

        Assert.Equal(3, allocateLength);
        Assert.Equal(bytes.Length, writer.Position);
        Assert.True(bytes.SequenceEqual(compare));

        TLReader reader = new(bytes);
        string readed = reader.ReadString(Encoding.UTF8);
        reader.EndRead();

        Assert.Equal(bytes.Length, reader.Position);
        Assert.Equal(stringValue, readed);
    }
}