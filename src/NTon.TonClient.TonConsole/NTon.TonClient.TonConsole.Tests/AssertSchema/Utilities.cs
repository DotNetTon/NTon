using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void ServiceStatus(ServiceStatus schema)
    {
        Assert.True(schema.RestOnline);
        Assert.Equal(100, schema.IndexingLatency);
        Assert.Equal(123456U, schema.LastKnownMasterchainSeqNo);
    }
    public static void AddressInfo(AddressInfo schema)
    {
        Assert.Equal(Address.ToRawString(), schema.RawForm);
        Assert.Equal(new()
        {
            Base64 = "EQDaaxtmY6Dk0YzIV0zNnbUpbjZ92TJHBvO72esc0srwv8K2",
            Base64Url = "EQDaaxtmY6Dk0YzIV0zNnbUpbjZ92TJHBvO72esc0srwv8K2"
        }, schema.Bounceable);
        Assert.Equal(new()
        {
            Base64 = "UQDaaxtmY6Dk0YzIV0zNnbUpbjZ92TJHBvO72esc0srwv59z",
            Base64Url = "UQDaaxtmY6Dk0YzIV0zNnbUpbjZ92TJHBvO72esc0srwv59z"
        }, schema.NonBounceable);
        Assert.Equal("raw_form", schema.GivenType);
        Assert.False(schema.TestOnly);
    }
}