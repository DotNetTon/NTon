namespace NTon.TonClient.TonCenter;

public static class TonCenterEndPoint
{
    public const string Domain = "toncenter.com";
    public const string BaseUrlPattern = "{0}://{1}{2}/api/v{3}/";
    public const string TestNetDomain = "testnet";
    public static Uri GetUri(
        int apiVersion,
        NetworkType networkType = NetworkType.Main,
        string protocol = "https",
        string? domain = null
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
            apiVersion
        ));
    }
}