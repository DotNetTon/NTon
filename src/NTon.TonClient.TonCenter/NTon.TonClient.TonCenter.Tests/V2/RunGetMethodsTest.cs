using NTon.Base.TLB.Stack;
using NTon.TLB.Cells;
using NTon.TonClient.TonCenter.V2;

namespace NTon.TonClient.TonCenter.Tests.V2;

public class RunGetMethodsTest : BaseTonCenterClientV2Test
{
    [Fact]
    public async Task EmptyArgs()
    {
        ArgumentException ex = await Assert.ThrowsAsync<ArgumentException>(() => Api.RunGetMethod(new()
        {
            Address = AssertSchema.Address,
            MethodName = "method"
        }, TestContext.Current.CancellationToken));
        Assert.Equal("Need to specify stack arguments. (Parameter 'request')", ex.Message);
    }

    [Fact]
    public async Task RunGetMethod()
    {
        HttpHandler.SetupResponse("RunGetMethodResponse");

        RunGetMethodResult schema = await Api.RunGetMethod(new()
        {
            Address = AssertSchema.Address,
            MethodName = "method",
            Stack = []
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, $"/api/v2/runGetMethod", "RunGetMethodEmpty");
        AssertSchema.RunGetMethodResult(schema);
    }

    [Fact]
    public async Task RunGetMethodWithArgs()
    {
        HttpHandler.SetupResponse("RunGetMethodResponse");

        RunGetMethodResult schema = await Api.RunGetMethod(new()
        {
            Address = AssertSchema.Address,
            MethodName = "method",
            VmStack = GetArgs()
        }, TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Post, $"/api/v2/runGetMethod", "RunGetMethodWithArgs");
        AssertSchema.RunGetMethodResult(schema);
    }
    internal static VmStack GetArgs()
    {
        return new VmStack(
            VmValueTinyInt.One,
            new VmValueInt(AssertSchema.EventId.ToInt256()),
            new VmValueCell(Cell.Empty),
            new VmValueCellSlice(Cell.Empty)
        );
    }
    internal static void AssertStack(VmStack stack)
    {
        Assert.Equal(5, stack.Count);
        Assert.Equal(AssertSchema.EventId.ToInt256(), Assert.IsType<VmValueInt>(stack.Pop()).Value);
        Assert.Equal(1, Assert.IsType<VmValueTinyInt>(stack.Pop()).Value);
        Assert.Equal(Cell.Empty, Assert.IsType<VmValueCell>(stack.Pop()).Cell);
        Assert.Equal(
            [new VmValueInt(AssertSchema.EventId.ToInt256())],
            Assert.IsType<VmValueTuple>(stack.Pop())
        );
        Assert.IsType<VmValueNull>(stack.Pop());
        Assert.Empty(stack);
    }
}