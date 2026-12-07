using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void MessageConsequences(MessageConsequences schema)
    {
        AccountEvent(schema.Event);
        Risk(schema.Risk);
        Trace(schema.Trace);
    }
}