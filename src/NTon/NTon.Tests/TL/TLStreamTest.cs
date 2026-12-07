using System.Security.Cryptography;
using NTon.TL;
using NTon.TL.Bool;
using NTon.Utils;

namespace NTon.Tests.TL;

public class TLStreamTest
{
    private readonly byte[] _data = new byte[1024];
    [Fact]
    public void Int24()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        int value = 1234567890;
        writer.WriteInt24(value);

        Assert.Equal(9831122, reader.ReadInt24());
        Assert.Equal(3, writer.Position);
        Assert.Equal(3, reader.Position);
    }

    [Fact]
    public void Int32()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        int value = 1234567890;
        writer.Write(value);

        Assert.Equal(value, reader.ReadInt32());
        Assert.Equal(4, writer.Position);
        Assert.Equal(4, reader.Position);
    }

    [Fact]
    public void UInt32()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        uint value = 1234567890;
        writer.Write(value);

        Assert.Equal(value, reader.ReadUInt32());
        Assert.Equal(4, writer.Position);
        Assert.Equal(4, reader.Position);
    }

    [Fact]
    public void Int64()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        long value = 12345678900987654;
        writer.Write(value);

        Assert.Equal(value, reader.ReadInt64());
        Assert.Equal(8, writer.Position);
        Assert.Equal(8, reader.Position);
    }

    [Fact]
    public void UInt64()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        ulong value = 12345678900987654;
        writer.Write(value);

        Assert.Equal(value, reader.ReadUInt64());
        Assert.Equal(8, writer.Position);
        Assert.Equal(8, reader.Position);
    }

    [Fact]
    public void Double()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        double value = 123456789.00987654;
        writer.Write(value);

        Assert.Equal(value, reader.ReadDouble());
        Assert.Equal(8, writer.Position);
        Assert.Equal(8, reader.Position);
    }

    [Fact]
    public void Int128()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        Int128 value = System.Int128.Parse("1234567890098765412345678900987654");
        writer.Write(value);

        Assert.Equal(value, reader.ReadInt128());
        Assert.Equal(16, writer.Position);
        Assert.Equal(16, reader.Position);
    }

    [Fact]
    public void UInt128()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        UInt128 value = System.UInt128.Parse("1234567890098765412345678900987654");
        writer.Write(value);

        Assert.Equal(value, reader.ReadUInt128());
        Assert.Equal(16, writer.Position);
        Assert.Equal(16, reader.Position);
    }

    [Fact]
    public void Byte()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        byte value = 123;
        writer.Write(value);

        Assert.Equal(value, reader.ReadByte());
        Assert.Equal(1, writer.Position);
        Assert.Equal(1, reader.Position);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Bool(bool value)
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        writer.Write(value);

        Assert.Equal(value, reader.ReadBool());
        Assert.Equal(4, writer.Position);
        Assert.Equal(4, reader.Position);
    }

    [Fact]
    public void Bytes()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        int length = 768;
        Span<byte> value = stackalloc byte[length];

        RandomNumberGenerator.Fill(value);
        writer.Write(value);

        Assert.Equal(value, reader.ReadBytes(length));
        Assert.Equal(length, writer.Position);
        Assert.Equal(length, reader.Position);
    }

    [Fact]
    public void AllocateBytes()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        int length = 768;
        Span<byte> allocated1 = writer.AllocateBytes(length / 2);
        Span<byte> allocated2 = writer.AllocateBytes(length / 2);

        RandomNumberGenerator.Fill(allocated1);
        RandomNumberGenerator.Fill(allocated2);

        Assert.Equal(allocated1, reader.ReadBytes(length / 2));
        Assert.Equal(allocated2, reader.ReadBytes(length / 2));
        Assert.Equal(length, writer.Position);
        Assert.Equal(length, reader.Position);
    }

    [Fact]
    public void ClearBytes()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);

        RandomNumberGenerator.Fill(_data);

        writer.ClearBytes(_data.Length / 2);
        writer.ClearBytes(_data.Length / 2);

        Assert.Equal(_data, reader.ReadBytes(_data.Length));
        Assert.Equal(new byte[_data.Length], _data);
        Assert.Equal(_data.Length, writer.Position);
        Assert.Equal(_data.Length, reader.Position);
    }

    [Fact]
    public void ReadSchema()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        True value = True.Instance;
        int dataSize = 4;

        writer.WriteSchema(value, true);

        Assert.Equal(value, reader.ReadSchema<True>());
        Assert.Equal(dataSize, writer.Position);
        Assert.Equal(dataSize, reader.Position);
    }

    [Fact]
    public void ReadUnexpectedSchema()
    {
        TLWriter writer = new(_data);
        True value = True.Instance;
        int dataSize = 4;

        writer.WriteSchema(value, true);

        TLReaderException ex = Assert.Throws<TLReaderException>(() => {
            TLReader reader = new(_data);
            reader.ReadSchema<False>();
        });
        Assert.Equal(dataSize, writer.Position);
        Assert.Equal(
            $"Invalid prefix: 0x{False.OpCode.ToHex()} expected, actual 0x{True.OpCode.ToHex()}.",
            ex.Message
        );
    }

    [Fact]
    public void ReadBoxedSchema()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        True value = True.Instance;
        int dataSize = 4;

        writer.WriteSchema(value, true);

        Assert.Equal(value, reader.ReadSchema<ITLBoolValue>());
        Assert.Equal(dataSize, writer.Position);
        Assert.Equal(dataSize, reader.Position);
    }

    [Fact]
    public void ReadUnexpectedBoxedSchema()
    {
        TLWriter writer = new(_data);
        int dataSize = 4;

        writer.Write(new byte[dataSize]);

        TLReaderException ex = Assert.Throws<TLReaderException>(() => {
            TLReader reader = new(_data);
            reader.ReadSchema<ITLBoolValue>();
        });
        Assert.Equal(dataSize, writer.Position);
        Assert.Equal(
            $"Invalid prefix: 0x[{True.OpCode.ToHex()},{False.OpCode.ToHex()}] expected, actual 0x0.",
            ex.Message
        );
    }

    [Fact]
    public void SchemasList()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        List<Hash> values = [];
        int count = 10;

        for (int i = 0; i < count; i++)
            values.Add(Hash.CreateRandom());

        int dataSize = 4 + Hash.BytesSize * count;

        writer.WriteSchemas(values, false);

        Assert.Equal(values, reader.ReadSchemas<Hash>());
        Assert.Equal(dataSize, writer.Position);
        Assert.Equal(dataSize, reader.Position);
    }

    [Fact]
    public void SchemasListBoxed()
    {
        TLReader reader = new(_data);
        TLWriter writer = new(_data);
        List<ITLBoolValue> values = [];

        for (int i = 0; i < 5; i++)
            values.Add(True.Instance);

        for (int i = 0; i < 5; i++)
            values.Add(False.Instance);

        int dataSize = 4 + values.Count * 4;

        writer.WriteSchemas(values, true);

        Assert.Equal(values, reader.ReadSchemas<ITLBoolValue>());
        Assert.Equal(dataSize, writer.Position);
        Assert.Equal(dataSize, reader.Position);
    }
}