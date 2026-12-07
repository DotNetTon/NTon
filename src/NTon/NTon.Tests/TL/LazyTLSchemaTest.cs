using NTon.TL;
using NTon.TL.Bool;
using NTon.TL.Lazy;

namespace NTon.Tests.TL;

public class LazyTLSchemaTest
{
    private readonly byte[] _tlSchema;
    public LazyTLSchemaTest()
    {
        int payloadSize = True.Instance.GetPayloadSize(true);
        _tlSchema = new byte[TLArray.GetSize(payloadSize)];
        TLWriter writer = new(_tlSchema);

        True.Instance.ToBytes(writer.AllocateTLArray(payloadSize), true);
        writer.EndWrite();
    }

    [Fact]
    public void DeserializeUntyped()
    {
        TLReader reader = new(_tlSchema);
        LazyTLSchema lazy = new(ref reader);

        Assert.Equal(_tlSchema.Length, lazy.PayloadSize);
        Assert.Equal(True.Instance, lazy.Value);
    }

    [Fact]
    public void DeserializeTyped()
    {
        TLReader reader = new(_tlSchema);
        LazyTLSchema<True> lazy = new(ref reader);

        Assert.Equal(_tlSchema.Length, lazy.PayloadSize);
        Assert.Equal(True.Instance, lazy.Value);
    }

    [Fact]
    public void DeserializeException()
    {
        _tlSchema[1] = 0xFF;

        TLReader reader = new(_tlSchema);
        LazyTLSchema lazy = new(ref reader);

        Assert.Throws<TLReaderException>(() => lazy.Value);
    }

    [Fact]
    public void SerializeOriginUntyped()
    {
        TLReader reader = new(_tlSchema);
        LazyTLSchema lazy = new(ref reader);
        byte[] bytes = new byte[_tlSchema.Length];
        TLWriter writer = new(bytes);

        lazy.Serialize(ref writer);

        Assert.Equal(_tlSchema.Length, lazy.PayloadSize);
        Assert.Equal(_tlSchema, bytes);
    }

    [Fact]
    public void SerializeOriginTyped()
    {
        TLReader reader = new(_tlSchema);
        LazyTLSchema<True> lazy = new(ref reader);
        byte[] bytes = new byte[_tlSchema.Length];
        TLWriter writer = new(bytes);

        lazy.Serialize(ref writer);

        Assert.Equal(_tlSchema.Length, lazy.PayloadSize);
        Assert.Equal(_tlSchema, bytes);
    }

    [Fact]
    public void SerializeInvalidUntyped()
    {
        _tlSchema[1] = 0xFF;

        TLReader reader = new(_tlSchema);
        LazyTLSchema lazy = new(ref reader);
        byte[] bytes = new byte[_tlSchema.Length];

        TLWriterException ex = Assert.Throws<TLWriterException>(() =>
        {
            TLWriter writer = new(bytes);
            lazy.Serialize(ref writer);
        });

        Assert.Equal(
            $"Cannot serialize data with type '{nameof(ITLSchema)}' because it's invalid. " +
            $"Deserialize error: Unknown TL schema with opcode '0x997275FF'.",
            ex.Message
        );
    }

    [Fact]
    public void SerializeInvalidTyped()
    {
        _tlSchema[1] = 0xFF;

        TLReader reader = new(_tlSchema);
        LazyTLSchema<True> lazy = new(ref reader);
        byte[] bytes = new byte[_tlSchema.Length];

        TLWriterException ex = Assert.Throws<TLWriterException>(() =>
        {
            TLWriter writer = new(bytes);
            lazy.Serialize(ref writer);
        });

        Assert.Equal(
            $"Cannot serialize data with type '{nameof(True)}' because it's invalid. " +
            $"Deserialize error: Invalid prefix: 0x997275B5 expected, actual 0x997275FF.",
            ex.Message
        );
    }

    [Fact]
    public void SerializeUntyped()
    {
        LazyTLSchema lazy = new(True.Instance);
        byte[] bytes = new byte[_tlSchema.Length];
        TLWriter writer = new(bytes);

        lazy.Serialize(ref writer);

        Assert.Equal(_tlSchema.Length, lazy.PayloadSize);
        Assert.Equal(_tlSchema, bytes);
    }

    [Fact]
    public void SerializeTyped()
    {
        LazyTLSchema<True> lazy = new(True.Instance);
        byte[] bytes = new byte[_tlSchema.Length];
        TLWriter writer = new(bytes);

        lazy.Serialize(ref writer);

        Assert.Equal(_tlSchema.Length, lazy.PayloadSize);
        Assert.Equal(_tlSchema, bytes);
    }

    [Fact]
    public void Equality()
    {
        LazyTLSchema lazy1 = new(True.Instance);
        LazyTLSchema lazy2 = new(True.Instance);
        LazyTLSchema lazy3 = new(False.Instance);
        LazyTLSchema? lazy4 = null;

        Assert.Equal(lazy1, lazy2);
        Assert.NotEqual(lazy1, lazy3);
        Assert.NotEqual(lazy1, lazy4);
    }
}