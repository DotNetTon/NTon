namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="RatesApiInterface.ChartRates"/>.
/// </summary>
public readonly record struct ChartRatesRequest
{
    /// <summary>
    /// Accept jetton master address.
    /// </summary>
    public IAddress Token { get; init; }
    public string? Currency { get; init; }
    public uint? StartDate { get; init; }
    public uint? EndDate { get; init; }
    public uint? PointsCount { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new(5)
        {
            new("token", Token.ToFriendlyString())
        };

        if (!string.IsNullOrEmpty(Currency))
            data.Add("currency", Currency);

        if (StartDate.HasValue)
            data.Add("start_date", StartDate.Value.ToString());

        if (EndDate.HasValue)
            data.Add("end_date", EndDate.Value.ToString());

        if (PointsCount.HasValue)
            data.Add("points_count", PointsCount.Value.ToString());

        return data;
    }
}