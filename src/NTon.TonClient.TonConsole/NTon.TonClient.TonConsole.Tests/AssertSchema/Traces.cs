using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void TraceID(TraceID schema)
    {
        Assert.Equal(new TraceID
        {
            Id = EventId,
            Utime = 53581466000001
        }, schema);
    }
    public static void Trace(Trace schema)
    {
        Assert.NotNull(schema.Children);
        Assert.Empty(schema.Children);
        Assert.NotNull(schema.Emulated);
        Assert.False(schema.Emulated);
        Assert.Equal(2, schema.Interfaces.Count);
        Assert.Equal("wallet", schema.Interfaces[0]);
        Assert.Equal("tep62_item", schema.Interfaces[1]);
        Transaction(schema.Transaction);
    }
}