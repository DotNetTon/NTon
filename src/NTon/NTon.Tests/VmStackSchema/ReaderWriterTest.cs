using NTon.Base.TLB.Stack;
using NTon.TLB;

namespace NTon.Tests.VmStackSchema;

public class ReaderWriterTest
{
    [Fact]
    public void Direction()
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreInteger(long.MaxValue);
        writer.StoreCellSlice(Address.CreateRandom());
        writer.StoreCell((ITLBSchema?)null);

        VmStack stack = writer.EndStack();

        Assert.Equal(3, stack.Count);
        Assert.IsType<VmValueNull>(stack.Pop());
        Assert.IsType<VmValueCellSlice>(stack.Pop());
        Assert.IsType<VmValueTinyInt>(stack.Pop());
    }

    [Fact]
    public void Integer()
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreInteger(long.MaxValue);
        writer.EndStack();
    }
}