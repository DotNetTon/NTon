namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="AccountsApiInterface.Event"/>.
/// </summary>
public readonly record struct AccountEventRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }

    /// <summary>
    /// The event ID.
    /// </summary>
    public Hash EventId { get; init; }

    /// <summary>
    /// The value of the HTTP header 'Accept-Language'.
    /// </summary>
    public string? AcceptLanguage { get; init; }

    /// <summary>
    /// Filter actions where requested account is not real subject (for example sender or receiver jettons).
    /// <para>Default value : false</para>
    /// </summary>
    public bool? SubjectOnly { get; init; }
    public UriQueryParams? GetData()
    {
        UriQueryParams? data = null;

        if (SubjectOnly.HasValue)
            data = [new("subject_only", SubjectOnly.Value.ToHttpString())];

        return data;
    }
    public Dictionary<string, string>? GetHeaders()
    {
        Dictionary<string, string>? headers = null;

        if (!string.IsNullOrEmpty(AcceptLanguage))
            headers = new() { { HttpExtensions.HeaderAcceptLanguage, AcceptLanguage } };

        return headers;
    }
}