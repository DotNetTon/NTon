using NTon.Base.TLB.Messages;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Tests.TLBSchemas;

public class MaybeTest
{
    [Theory]
    [MemberData(nameof(SchemaData))]
    public void Schema(TickTock? tickTock, byte[] data)
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreMaybe(tickTock);

        Cell cell = builder.EndCell();

        Assert.Equal(1 + (tickTock?.GetPayloadSize() ?? 0), cell.BitsCount);
        Assert.Equal(0, cell.Refs.Count);
        Assert.Equal(data.AsSpan(), cell.Payload.Span);

        CellSlice slice = cell.BeginParse();
        TickTock? tickTockCompare = slice.LoadMaybe<TickTock>();
        slice.EndParse();

        Assert.Equal(tickTockCompare, tickTock);
    }

    [Theory]
    [MemberData(nameof(SchemaData))]
    public void Serializer(TickTock? tickTock, byte[] data)
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreMaybe(tickTock, (ref b, v) => v.Serialize(ref b));

        Cell cell = builder.EndCell();

        Assert.Equal(1 + (tickTock?.GetPayloadSize() ?? 0), cell.BitsCount);
        Assert.Equal(0, cell.Refs.Count);
        Assert.Equal(data.AsSpan(), cell.Payload.Span);

        CellSlice slice = cell.BeginParse();
        TickTock? tickTockCompare = slice.LoadMaybe((ref s) => s.Load<TickTock>());
        slice.EndParse();

        Assert.Equal(tickTockCompare, tickTock);
    }

    [Theory]
    [MemberData(nameof(ValueData))]
    public void Value(byte? value, byte[] data)
    {
        int bitsCount = 5;
        CellBuilder builder = Cell.BeginCell();
        builder.StoreMaybeValue(value, (ref b, v) => b.StoreUInt8(v, bitsCount));

        Cell cell = builder.EndCell();

        Assert.Equal(1 + (value.HasValue ? bitsCount : 0), cell.BitsCount);
        Assert.Equal(0, cell.Refs.Count);
        Assert.Equal(data.AsSpan(), cell.Payload.Span);

        CellSlice slice = cell.BeginParse();
        byte? valueCompare = slice.LoadMaybeValue((ref s) => s.LoadUInt8(bitsCount));
        slice.EndParse();

        Assert.Equal(valueCompare, value);
    }

    [Theory]
    [MemberData(nameof(RefData))]
    public void Ref(Cell? @ref, byte[] data)
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreMaybeRef(@ref);

        Cell cell = builder.EndCell();

        Assert.Equal(1, cell.BitsCount);

        if (@ref is not null)
        {
            Assert.Equal(1, cell.Refs.Count);
            Assert.Equal(data.AsSpan(), cell.Refs[0].Payload.Span);
            Assert.Equal(new byte[] { 0b11000000 }, cell.Payload.Span);
        }
        else
        {
            Assert.Equal(0, cell.Refs.Count);
            Assert.Equal(new byte[] { 0b01000000 }, cell.Payload.Span);
        }

        CellSlice slice = cell.BeginParse();
        Cell? refCompare = slice.LoadMaybeRef();
        slice.EndParse();

        Assert.Equal(refCompare, @ref);
    }

    [Theory]
    [MemberData(nameof(RefSchemaData))]
    public void RefSchema(TickTock? tickTock, byte[] data)
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreMaybeRef(tickTock);

        Cell cell = builder.EndCell();

        Assert.Equal(1, cell.BitsCount);

        if (tickTock is not null)
        {
            Assert.Equal(1, cell.Refs.Count);
            Assert.Equal(data.AsSpan(), cell.Refs[0].Payload.Span);
            Assert.Equal(new byte[] { 0b11000000 }, cell.Payload.Span);
        }
        else
        {
            Assert.Equal(0, cell.Refs.Count);
            Assert.Equal(new byte[] { 0b01000000 }, cell.Payload.Span);
        }

        CellSlice slice = cell.BeginParse();
        TickTock? tickTockCompare = slice.LoadMaybeRef<TickTock>();
        slice.EndParse();

        Assert.Equal(tickTockCompare, tickTock);
    }

    public static IEnumerable<object?[]> SchemaData()
    {
        return [
            [new TickTock { Tick = false, Tock = true }, new byte[] { 0b10110000 }],
            [null, new byte[] { 0b01000000 }]
        ];
    }
    public static IEnumerable<object?[]> ValueData()
    {
        return [
            [(byte?)24, new byte[] { 0b11100010 }],
            [null, new byte[] { 0b01000000 }]
        ];
    }
    public static IEnumerable<object?[]> RefData()
    {
        return [
            [Cell.Empty, Cell.Empty.Payload.ToArray()],
            [null, Array.Empty<byte>() ]
        ];
    }
    public static IEnumerable<object?[]> RefSchemaData()
    {
        return [
            [new TickTock { Tick = false, Tock = true }, new byte[] { 0b01100000 }],
            [null, Array.Empty<byte>() ]
        ];
    }
}