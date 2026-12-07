using System.Buffers.Binary;
using NTon.TL;
using NTon.TL.Bool;

namespace NTon.Tests.TL;

public class TLSchemaMapTest
{
    [Fact]
    public void Primitives()
    {
        Assert.Equal(19, TLSchemaMap.OpCodeMap.Count);
        Assert.Equal(19, TLSchemaMap.TypeMap.Count);
    }

    [Fact]
    public void Deserialize()
    {
        byte[] data = BitConverter.GetBytes(True.OpCode);
        IDeserializableTLSchema schema = TLSchemaMap.Deserialize(data);

        Assert.IsType<True>(schema);
    }

    [Fact]
    public void DeserializeUnknown()
    {
        byte[] data = [1, 2, 3, 4];

        TLReaderException ex = Assert.Throws<TLReaderException>(() => TLSchemaMap.Deserialize(data));
        Assert.Equal("Unknown TL schema with opcode '0x4030201'.", ex.Message);
        Assert.Equal(data, ex.ReaderData);
    }

    [Fact]
    public void DeserializeEndRead()
    {
        byte[] data = new byte[8];
        BinaryPrimitives.WriteUInt32LittleEndian(data, True.OpCode);

        TLReaderException ex = Assert.Throws<TLReaderException>(() => TLSchemaMap.Deserialize(data));
        Assert.Equal("The buffer was not read fully. 4 bytes of 8 were read.", ex.Message);
        Assert.Equal(data, ex.ReaderData);
    }

    [Fact]
    public void DeserializeSchema()
    {
        byte[] data = BitConverter.GetBytes(True.OpCode);
        True schema = TLSchemaMap.DeserializeSchema<True>(data);

        Assert.Equal(True.Instance, schema);
    }

    [Fact]
    public void DeserializeSchemaEndRead()
    {
        byte[] data = new byte[8];
        BinaryPrimitives.WriteUInt32LittleEndian(data, True.OpCode);

        TLReaderException ex = Assert.Throws<TLReaderException>(() => TLSchemaMap.DeserializeSchema<True>(data));
        Assert.Equal("The buffer was not read fully. 4 bytes of 8 were read.", ex.Message);
        Assert.Equal(data, ex.ReaderData);
    }

    [Fact]
    public void DeserializeSchemaWrongType()
    {
        byte[] data = BitConverter.GetBytes(True.OpCode);

        TLReaderException ex = Assert.Throws<TLReaderException>(() => TLSchemaMap.DeserializeSchema<False>(data));
        Assert.Equal("Invalid prefix: 0xBC799737 expected, actual 0x997275B5.", ex.Message);
        Assert.Equal(data, ex.ReaderData);
    }

    [Fact]
    public void DeserializeBoxedSchema()
    {
        byte[] data = BitConverter.GetBytes(True.OpCode);
        ITLBoolValue schema = TLSchemaMap.DeserializeSchema<ITLBoolValue>(data);

        Assert.IsType<True>(schema);
    }

    [Fact]
    public void DeserializeBoxedSchemaEndRead()
    {
        byte[] data = new byte[8];
        BinaryPrimitives.WriteUInt32LittleEndian(data, True.OpCode);

        TLReaderException ex = Assert.Throws<TLReaderException>(
            () => TLSchemaMap.DeserializeSchema<ITLBoolValue>(data)
        );
        Assert.Equal("The buffer was not read fully. 4 bytes of 8 were read.", ex.Message);
        Assert.Equal(data, ex.ReaderData);
    }

    [Fact]
    public void DeserializeBoxedSchemaWrongType()
    {
        byte[] data = BitConverter.GetBytes(TransactionIdent.OpCode);

        TLReaderException ex = Assert.Throws<TLReaderException>(
            () => TLSchemaMap.DeserializeSchema<ITLBoolValue>(data)
        );
        Assert.Equal("Invalid prefix: 0x[997275B5,BC799737] expected, actual 0x2AE0D31F.", ex.Message);
        Assert.Equal(data, ex.ReaderData);
    }
}