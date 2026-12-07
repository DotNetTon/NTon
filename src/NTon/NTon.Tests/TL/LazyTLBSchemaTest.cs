using NTon.TL;
using NTon.TL.Lazy;
using NTon.TLB.Cells.Bag;

namespace NTon.Tests.TL;

public class LazyTLBSchemaTest
{
    private readonly Hash _schema = Hash.CreateRandom();
    private readonly byte[] _tlbSchema;
    public LazyTLBSchemaTest()
    {
        BoC boc = _schema.ToCell().ToBoC(new BoCParams { WithCrc = true });
        int payloadSize = boc.GetPayloadSize();
        _tlbSchema = new byte[TLArray.GetSize(payloadSize)];
        TLWriter writer = new(_tlbSchema);

        boc.ToBytes(writer.AllocateTLArray(payloadSize));
        writer.EndWrite();
    }

    [Fact]
    public void Deserialize()
    {
        TLReader reader = new(_tlbSchema);
        LazyTLBSchema<Hash> lazy = new(ref reader);

        Assert.Equal(_tlbSchema.Length, lazy.PayloadSize);
        Assert.Equal(_schema, lazy.Value);
    }

    [Fact]
    public void DeserializeException()
    {
        _tlbSchema[1] = 0xFF;

        TLReader reader = new(_tlbSchema);
        LazyTLBSchema<Hash> lazy = new(ref reader);

        Assert.Throws<BoCException>(() => lazy.Value);
    }

    [Fact]
    public void SerializeOrigin()
    {
        TLReader reader = new(_tlbSchema);
        LazyTLBSchema<Hash> lazy = new(ref reader);
        byte[] bytes = new byte[_tlbSchema.Length];
        TLWriter writer = new(bytes);

        lazy.Serialize(ref writer);

        Assert.Equal(_tlbSchema.Length, lazy.PayloadSize);
        Assert.Equal(_tlbSchema, bytes);
    }

    [Fact]
    public void SerializeInvalidTyped()
    {
        _tlbSchema[1] = 0xFF;

        TLReader reader = new(_tlbSchema);
        LazyTLBSchema<Hash> lazy = new(ref reader);
        byte[] bytes = new byte[_tlbSchema.Length];

        TLWriterException ex = Assert.Throws<TLWriterException>(() =>
        {
            TLWriter writer = new(bytes);
            lazy.Serialize(ref writer);
        });

        Assert.Equal(
            $"Cannot serialize data with type '{nameof(Hash)}' because it's invalid. " +
            $"Deserialize error: Invalid prefix: 0x729CEEB5 expected, actual 0x729CEEFF.",
            ex.Message
        );
    }

    [Fact]
    public void Serialize()
    {
        LazyTLBSchema<Hash> lazy = new(_schema);
        byte[] bytes = new byte[_tlbSchema.Length];
        TLWriter writer = new(bytes);

        lazy.Serialize(ref writer);

        Assert.Equal(_tlbSchema.Length, lazy.PayloadSize);
        Assert.Equal(_tlbSchema, bytes);
    }

    [Fact]
    public void Equality()
    {
        LazyTLBSchema<Hash> lazy1 = new(_schema);
        LazyTLBSchema<Hash> lazy2 = new(_schema);
        LazyTLBSchema<Hash> lazy3 = new(Hash.CreateRandom());
        LazyTLBSchema<Hash>? lazy4 = null;

        Assert.Equal(lazy1, lazy2);
        Assert.NotEqual(lazy1, lazy3);
        Assert.NotEqual(lazy1, lazy4);
    }
}