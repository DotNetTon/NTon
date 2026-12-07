using NTon.Base.TLB.Messages;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="AccountsApiInterface.EmulateMessageToAccountEvent"/> or <see cref="EmulationApiInterface.MessageToAccountEvent"/>.
/// </summary>
public readonly record struct EmulateMessageToAccountEventRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }

    /// <inheritdoc cref="TLB.Cells.Bag.BoC"/>
    public BoC BoC { get; init; }

    /// <summary>
    /// The message to send.
    /// <para>When this parameter is specified, the message will be serialized to <see cref="TLB.Cells.Bag.BoC"/> and set to the parameter <see cref="BoC"/>.</para>
    /// </summary>
    public IMessage? Message
    {
        get;
        init
        {
            field = value;

            if (value is not null)
                BoC = value.ToCell().ToBoC();
        }
    }

    /// <summary>
    /// The value of the HTTP header 'Accept-Language'.
    /// </summary>
    public string? AcceptLanguage { get; init; }
    public bool? IgnoreSignatureCheck { get; init; }

    public UriQueryParams? GetData()
    {
        UriQueryParams? data = null;

        if (IgnoreSignatureCheck.HasValue)
            data = [new("ignore_signature_check", IgnoreSignatureCheck.Value.ToHttpString())];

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