namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="AccountsApiInterface.Events"/>.
/// </summary>
public readonly record struct AccountEventsRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }

    /// <summary>
    /// The value of the HTTP header 'Accept-Language'.
    /// </summary>
    public string? AcceptLanguage { get; init; }

    /// <summary>
    /// Show only events that are initiated by this account.
    /// <para>Default value : false</para>
    /// </summary>
    public bool? Initiator { get; init; }

    /// <summary>
    /// Filter actions where requested account is not real subject (for example sender or receiver jettons).
    /// <para>Default value : false</para>
    /// </summary>
    public bool? SubjectOnly { get; init; }

    /// <summary>
    /// Omit this parameter to get last events.
    /// </summary>
    public ulong? BeforeLt { get; init; }
    public uint Limit { get; init; }
    public uint? StartDate { get; init; }
    public uint? EndDate { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new(6)
        {
            { "limit", Limit.ToString() }
        };

        if (Initiator.HasValue)
            data.Add("initiator", Initiator.Value.ToHttpString());

        if (SubjectOnly.HasValue)
            data.Add("subject_only", SubjectOnly.Value.ToHttpString());

        if (BeforeLt.HasValue)
            data.Add("before_lt", BeforeLt.Value.ToString());

        if (StartDate.HasValue)
            data.Add("start_date", StartDate.Value.ToString());

        if (EndDate.HasValue)
            data.Add("end_date", EndDate.Value.ToString());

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