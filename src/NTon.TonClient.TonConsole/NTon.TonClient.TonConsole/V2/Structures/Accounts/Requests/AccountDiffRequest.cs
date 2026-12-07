namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="AccountsApiInterface.Diff"/>.
/// </summary>
public readonly record struct AccountDiffRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }
    public uint StartDate { get; init; }
    public uint EndDate { get; init; }
    public UriQueryParams GetData()
    {
        return
        [
            new("start_date", StartDate.ToString()),
            new("end_date", EndDate.ToString())
        ];
    }
}