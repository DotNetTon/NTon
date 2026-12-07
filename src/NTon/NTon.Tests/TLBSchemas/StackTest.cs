using System.Numerics;
using NTon.Base.TLB.Stack;
using NTon.TLB;
using NTon.TLB.Cells;
using NativeInt128 = System.Int128;
using NativeInt256 = MissingValues.Int256;
using NativeUInt128 = System.UInt128;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.Tests.TLBSchemas;

public class StackTest
{
    private static readonly Cell Data = Cell.FromBase64(
        "te6cckECIAEAATYAAwwAAAoHAAsBCh8CAgUCGwIJBAACAGADGwICAwQbAUQCAf" +
        "///////////////////////////////3//////////BQFEAgAAAAAAAAAAAAAA" +
        "AAAAAAAAAAAAAAAAAACAAAAAAAAAAQYBEgH//////////wcBEgEAAAAAAAAAAQ" +
        "gBBAL/CQECABwCAAsdAgAMGgIADRkCAA4YAgAPFwIAEBYCABEVAgASFAIAHhMA" +
        "BAL/ABIBAAAAAAAAAAEAEgH//////////wBEAgAAAAAAAAAAAAAAAAAAAAAAAA" +
        "AAAAAAAACAAAAAAAAAAQBEAgH///////////////////////////////9/////" +
        "/////wECAxsBCQQAAgBgGwECBRsBCAdbzRUcAAABBgcAAR4AAgAABgcAABoQJhI="
    );

    [Fact]
    public void Deserialize()
    {
        VmStack vmStack = Data.Load<VmStack>();

        Assert.Equal(10, vmStack.Count);
        AssertValues(vmStack);

        // check empty stack
        Assert.Throws<InvalidOperationException>(vmStack.Pop);
    }

    [Fact]
    public void Serialize()
    {
        CellBuilder builder = Cell.BeginCell();
        builder.StoreInt32(123456789);
        builder.StoreRef(Cell.Empty);

        Cell cell = builder.EndCell();
        VmStack vmStack = new(
        [
            new VmValueNull(),
            new VmValueNan(),
            VmValueTinyInt.One,
            VmValueTinyInt.MinusOne,
            new VmValueInt(NativeInt256.Parse("9223372036854775809")),
            new VmValueInt(NativeInt256.Parse("-9223372036854775809")),
            new VmValueCell(cell),
            new VmValueCellSlice(cell),
            new VmValueCellBuilder(cell),
            new VmValueTuple([
                new VmValueNull(),
                new VmValueNan(),
                VmValueTinyInt.One,
                VmValueTinyInt.MinusOne,
                new VmValueInt(NativeInt256.Parse("9223372036854775809")),
                new VmValueInt(NativeInt256.Parse("-9223372036854775809")),
                new VmValueCell(cell),
                new VmValueCellSlice(cell),
                new VmValueCellBuilder(cell),
                new VmValueTuple([new VmValueNull()]),
                new VmValueTuple()
            ])
        ]);

        Assert.Equal(10, vmStack.Count);
        Assert.Equal(Data, vmStack.ToCell());
    }

    [Theory]
    [InlineData("02000000000000000000000000000000000000000000000000008000000000000001", "9223372036854775809")]
    [InlineData("0201FFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFFF7FFFFFFFFFFFFFFF", "-9223372036854775809")]
    public void IntegerAsHash(string dataHex, string value)
    {
        byte[] data = Convert.FromHexString(dataHex);
        NativeInt256 integer = NativeInt256.Parse(value);
        Hash hash = new(data.AsMemory(2));

        // test as Integer
        VmValueInt valueInt = new(integer);
        Cell cell = valueInt.ToCell();

        Assert.Equal(data, cell.Payload);
        Assert.Equal(data.AsSpan(2), valueInt.ValueAsHash.AsSpan());

        valueInt = (VmValueInt)cell.Load<IVmStackValue>();
        Assert.Equal(integer, valueInt.Value);
        Assert.Equal(hash, valueInt.ValueAsHash);

        // test as Hash
        valueInt = new(hash, valueInt.IsNegative);
        cell = valueInt.ToCell();

        Assert.Equal(data, cell.Payload);
        Assert.Equal(integer, valueInt.Value);
    }

    [Fact]
    public void IntToTiny()
    {
        NativeInt256 maxValue = long.MaxValue;
        NativeInt256 minValue = long.MinValue;

        Assert.True(VmValueTinyInt.TryFromValueInt(maxValue, out VmValueTinyInt? tinyInt));
        Assert.Equal(long.MaxValue, tinyInt.Value);

        Assert.True(VmValueTinyInt.TryFromValueInt(minValue, out tinyInt));
        Assert.Equal(long.MinValue, tinyInt.Value);

        Assert.False(VmValueTinyInt.TryFromValueInt(maxValue + NativeInt256.One, out _));
        Assert.False(VmValueTinyInt.TryFromValueInt(minValue - NativeInt256.One, out _));
    }

    [Fact]
    public void CreateFromNumber()
    {
        BigInteger bigInteger = (BigInteger)NativeUInt256.MaxValue + BigInteger.One;
        Assert.Throws<ArgumentException>(() => IVmStackValueInteger.CreateStackValue(bigInteger));

        AssertValueInteger<NativeUInt256, VmValueInt>(NativeUInt256.MaxValue, (NativeInt256)(-1));
        AssertValueInteger<NativeInt256, VmValueInt>(NativeInt256.MaxValue, NativeInt256.MaxValue);
        AssertValueInteger<NativeInt256, VmValueInt>(NativeInt256.MinValue, NativeInt256.MinValue);
        AssertValueInteger<NativeUInt128, VmValueInt>(NativeUInt128.MaxValue, (NativeInt256)NativeUInt128.MaxValue);
        AssertValueInteger<NativeInt128, VmValueInt>(NativeInt128.MaxValue, (NativeInt256)NativeInt128.MaxValue);
        AssertValueInteger<NativeInt128, VmValueInt>(NativeInt128.MinValue, (NativeInt256)NativeInt128.MinValue);
        AssertValueInteger<ulong, VmValueTinyInt>(ulong.MaxValue, (long)-1);
        AssertValueInteger<long, VmValueTinyInt>(long.MaxValue, long.MaxValue);
        AssertValueInteger<long, VmValueTinyInt>(long.MinValue, long.MinValue);
        AssertValueInteger<uint, VmValueTinyInt>(uint.MaxValue, (long)uint.MaxValue);
        AssertValueInteger<long, VmValueTinyInt>(int.MaxValue, (long)int.MaxValue);
        AssertValueInteger<long, VmValueTinyInt>(int.MinValue, (long)int.MinValue);
    }

    [Fact]
    public void CloneReversed()
    {
        IVmStackValue[] values =
        [
            new VmValueCell(Cell.Empty),
            new VmValueTinyInt(2)
        ];

        void AssertCollection(IVmStackValueCollection collection)
        {
            Assert.Equal(2, values.Length);

            foreach (IVmStackValue value in values)
                Assert.Equal(value, collection.Pop());
        }

        VmStackValueCollection collection = [.. values];
        VmStack stack = [.. values];

        AssertCollection(collection.CloneReverse());
        AssertCollection(stack.CloneReverse());
    }
    private static void AssertValues(IVmStackValueCollection values)
    {
        IVmStackValue value = values.Pop();
        Assert.IsType<VmValueNull>(value);

        value = values.Pop();
        Assert.IsType<VmValueNan>(value);

        VmValueTinyInt tinyInt = values.Pop<VmValueTinyInt>();
        Assert.Equal(1, tinyInt.Value);

        tinyInt = values.Pop<VmValueTinyInt>();
        Assert.Equal(-1, tinyInt.Value);

        VmValueInt bigInt = values.Pop<VmValueInt>();
        Assert.Equal(NativeInt256.Parse("9223372036854775809"), bigInt.Value);

        bigInt = values.Pop<VmValueInt>();
        Assert.Equal(NativeInt256.Parse("-9223372036854775809"), bigInt.Value);

        VmValueCell valueCell = values.Pop<VmValueCell>();
        Assert.Equal(32, valueCell.Cell.BitsCount);
        Assert.Equal(1, valueCell.Cell.Refs.Count);
        Assert.Equal(Cell.Empty, valueCell.Cell.Refs[0]);
        Assert.Equal(Convert.FromHexString("075BCD15"), valueCell.Cell.Payload);

        VmValueCellSlice valueCellSlice = values.Pop<VmValueCellSlice>();
        Assert.Equal(0, valueCellSlice.StartBits);
        Assert.Equal(32, valueCellSlice.EndBits);
        Assert.Equal(0, valueCellSlice.StartRef);
        Assert.Equal(1, valueCellSlice.EndRef);
        Assert.Equal(32, valueCellSlice.Cell.BitsCount);
        Assert.Equal(1, valueCellSlice.Cell.Refs.Count);
        Assert.Equal(Cell.Empty, valueCellSlice.Cell.Refs[0]);
        Assert.Equal(Convert.FromHexString("075BCD15"), valueCellSlice.Cell.Payload);

        VmValueCellBuilder valueCellBuilder = values.Pop<VmValueCellBuilder>();
        Assert.Equal(32, valueCellBuilder.Cell.BitsCount);
        Assert.Equal(1, valueCellBuilder.Cell.Refs.Count);
        Assert.Equal(Cell.Empty, valueCellBuilder.Cell.Refs[0]);
        Assert.Equal(Convert.FromHexString("075BCD15"), valueCellBuilder.Cell.Payload);

        VmValueTuple valueTuple;

        if (values is VmValueTuple)
        {
            valueTuple = values.Pop<VmValueTuple>();
            Assert.Single(valueTuple);

            value = valueTuple.Pop();
            Assert.IsType<VmValueNull>(value);

            valueTuple = values.Pop<VmValueTuple>();
            Assert.Empty(valueTuple);
        }
        else
        {
            valueTuple = values.Pop<VmValueTuple>();

            Assert.Equal(11, valueTuple.Count);
            AssertValues(valueTuple);
        }
    }
    private static void AssertValueInteger<TInt, TStackInt>(TInt value, object compareValue)
        where TInt : IBinaryInteger<TInt>
        where TStackInt : IVmStackValueInteger
    {
        IVmStackValue stackValue = IVmStackValueInteger.CreateStackValue(value);
        TStackInt valueInteger = Assert.IsType<TStackInt>(stackValue);
        Assert.Equal(valueInteger.Value.GetType(), compareValue.GetType());
        Assert.Equal(compareValue, valueInteger.Value);
    }
}