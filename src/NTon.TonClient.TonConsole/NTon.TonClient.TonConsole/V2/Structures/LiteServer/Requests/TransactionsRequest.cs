namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="LiteServerApiInterface.AccountTransactions"/>.
/// </summary>
public readonly record struct TransactionsRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }
    public uint Count { get; init; }
    public ulong Lt { get; init; }
    public Hash Hash { get; init; }
    public UriQueryParams GetData()
    {
        return new UriQueryParams(3)
        {
            { "count", Count.ToString() },
            { "lt", Lt.ToString() },
            { "hash", Hash.ToString() }
        };
    }
}