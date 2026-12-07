using NTon.Base.TLB.Currency;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="InscriptionsApiInterface.InscriptionOpTemplate"/>.
/// </summary>
public readonly record struct InscriptionOpTemplateRequest
{
    public InscriptionType Type { get; init; }
    public IAddress? Destination { get; init; }
    public string? Comment { get; init; }
    public string Operation { get; init; }
    public Coins Amount { get; init; }
    public string Ticker { get; init; }
    public IAddress Who { get; init; }
    public UriQueryParams GetData()
    {
        UriQueryParams data = new(7)
        {
            { "type", Type.ToString().ToLowerInvariant() },
            { "operation", Operation },
            { "amount", Amount.ToString() },
            { "ticker", Ticker },
            { "who", Who.ToFriendlyString() },
        };

        if (Destination != null)
            data.Add("destination", Destination.ToFriendlyString());

        if (!string.IsNullOrEmpty(Comment))
            data.Add("comment", Comment);

        return data;
    }
}