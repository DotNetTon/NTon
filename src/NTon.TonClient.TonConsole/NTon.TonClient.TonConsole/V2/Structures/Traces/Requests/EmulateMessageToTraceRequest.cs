using NTon.Base.TLB.Messages;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="TracesApiInterface.EmulateMessageToTrace"/> or <see cref="EmulationApiInterface.MessageToTrace"/>.
/// </summary>
public readonly record struct EmulateMessageToTraceRequest
{
    /// <inheritdoc cref="TLB.Cells.Bag.BoC"/>
    public BoC BoC { get; init; }

    /// <summary>
    /// The message to send.
    /// <para>When this parameter is specified, the message will be serialized to <see cref="TLB.Cells.Bag.BoC"/> and set to the parameter <see cref="BoC"/>.</para>
    /// </summary>
    public IMessage? Message
    {
        get => _message;
        init
        {
            _message = value;

            if (value is not null)
                BoC = value.ToCell().ToBoC();
        }
    }
    public bool? IgnoreSignatureCheck { get; init; }

    private readonly IMessage? _message;
    public UriQueryParams? GetData()
    {
        UriQueryParams? data = null;

        if (IgnoreSignatureCheck.HasValue)
            data = [new("ignore_signature_check", IgnoreSignatureCheck.Value.ToHttpString())];

        return data;
    }
}