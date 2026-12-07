namespace NTon.TonClient.TonStream;

public static class TonStreamEndPoint
{
    /// <summary>
    /// The name of GET parameter that contains API key.
    /// </summary>
    public const string ApiKeyGetParamName = "api_key";

    /// <summary>
    /// The name of HTTP header name that contains API key.
    /// </summary>
    public const string ApiKeyHeaderName = "X-Api-Key";
    public static Uri GetUri(
        string path = "api",
        int apiVersion = 1,
        string protocol = "https",
        NetworkType networkType = NetworkType.Main,
        string? domain = "tonstream.io"
    )
    {
        UriBuilder uriBuilder = new()
        {
            Scheme = protocol,
            Host = $"{GetNetworkSubDomain(networkType)}.{domain}",
            Path = $"{path}/v{apiVersion}/"
        };

        return uriBuilder.Uri;
    }
    public static string GetNetworkSubDomain(NetworkType networkType)
    {
        return networkType switch
        {
            NetworkType.Main => "mainnet",
            NetworkType.Test => "testnet",
            _ => throw new NotSupportedException($"Unhandled network type {networkType}."),
        };
    }
}