namespace NTon.TonClient.TonConsole;

public static class TonApiEndPoint
{
    public const string Domain = "tonapi.io";
    public const string BaseUrlPattern = "{0}://{1}{2}/v{3}/{4}";
    public const string TestNetDomain = "testnet";
    public static Uri GetUri(
        int apiVersion,
        NetworkType networkType = NetworkType.Main,
        string protocol = "https",
        string? domain = null,
        string? path = null
    )
    {
        return new(string.Format(BaseUrlPattern,
            protocol,
            networkType switch
            {
                NetworkType.Main => string.Empty,
                NetworkType.Test => TestNetDomain + ".",
                _ => throw new NotImplementedException($"Unhandled network type {networkType}."),
            },
            domain ?? Domain,
            apiVersion,
            path
        ));
    }
}