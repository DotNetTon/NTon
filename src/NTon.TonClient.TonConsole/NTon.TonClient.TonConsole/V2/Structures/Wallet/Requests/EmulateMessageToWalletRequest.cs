namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="WalletApiInterface.EmulateMessageToWallet"/> or <see cref="EmulationApiInterface.MessageToWallet"/>.
/// </summary>
public readonly record struct EmulateMessageToWalletRequest
{
    /// <inheritdoc cref="EmulationBoc"/>
    public EmulationBoc Data { get; init; }

    /// <summary>
    /// The value of the HTTP header 'Accept-Language'.
    /// </summary>
    public string? AcceptLanguage { get; init; }
    public Dictionary<string, string>? GetHeaders()
    {
        Dictionary<string, string>? headers = null;

        if (!string.IsNullOrEmpty(AcceptLanguage))
            headers = new() { { HttpExtensions.HeaderAcceptLanguage, AcceptLanguage } };

        return headers;
    }
}