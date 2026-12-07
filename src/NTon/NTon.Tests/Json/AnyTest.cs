using System.Text.Json;
using NTon.Base.TLB;
using NTon.Json;
using NTon.TLB.Cells;

namespace NTon.Tests.Json;

public class AnyTest
{
    [Fact]
    public void Empty()
    {
        Any any = Any.Empty;
        Any? anyJson = JsonSerializer.Deserialize<Any>(any.AsJson());

        Assert.Equal(any, anyJson);
    }
    
    [Fact]
    public void WithoutOpCode()
    {
        Any any = new (new Cell(new byte[] { 1, 2 }));
        Any? anyJson = JsonSerializer.Deserialize<Any>(any.AsJson());

        Assert.Equal(any, anyJson);
        Assert.Equal(any.OpCode, anyJson?.OpCode);
    }
    
    [Fact]
    public void WithOpCode()
    {
        Any any = new (new Cell(new byte[] { 1, 2, 3, 4 }));
        Any? anyJson = JsonSerializer.Deserialize<Any>(any.AsJson());

        Assert.Equal(any, anyJson);
        Assert.Equal(any.OpCode, anyJson?.OpCode);
    }

    [Fact]
    public void IgnoreJsonOpCode()
    {
        Any any = new (new Cell(new byte[] { 1, 2, 3, 4 }));
        string json = any.AsJson().Replace("0x1020304", "0x11223344");
        Any? anyJson = JsonSerializer.Deserialize<Any>(json);

        Assert.Equal(any, anyJson);
        Assert.Equal(any.OpCode, anyJson?.OpCode);
    }
}