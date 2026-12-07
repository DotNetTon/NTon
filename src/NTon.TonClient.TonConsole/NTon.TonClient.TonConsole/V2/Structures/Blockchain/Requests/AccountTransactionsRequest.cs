namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="BlockchainApiInterface.AccountTransactions"/>.
/// </summary>
public readonly record struct AccountTransactionsRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }

    /// <summary>
    /// Omit this parameter to get last events.
    /// </summary>
    public ulong? AfterLt { get; init; }

    /// <summary>
    /// Omit this parameter to get last events.
    /// </summary>
    public ulong? BeforeLt { get; init; }
    public ulong? Limit { get; init; }
    public SortOrder? SortOrder { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new(4);

        if (AfterLt.HasValue)
            data.Add("after_lt", AfterLt.Value.ToString());

        if (BeforeLt.HasValue)
            data.Add("before_lt", BeforeLt.Value.ToString());

        if (Limit.HasValue)
            data.Add("limit", Limit.Value.ToString());

        if (SortOrder.HasValue)
            data.Add("sort_order", SortOrder.Value.ToString().ToLower());

        return data;
    }
}