using NTon.Base.TLB.Messages;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="GaslessApiInterface.Estimate"/>.
/// </summary>
public readonly record struct GaslessEstimateRequest
{
    /// <summary>
    /// The Jetton to pay commission.
    /// </summary>
    public IAddress MasterId { get; init; }
    public IEnumerable<BoC> BoCs { get; init; }

    /// <summary>
    /// The messages to send.
    /// <para>When this parameter is specified, the message will be serialized to <see cref="BoC"/> and set to the parameter <see cref="BoCs"/>.</para>
    /// </summary>
    public IEnumerable<MessageRelaxed>? Messages
    {
        get => _messages;
        init
        {
            _messages = value;

            if (value is not null)
                BoCs = value.Select(message => message.ToCell().ToBoC());
        }
    }
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress WalletAddress { get; init; }
    public ByteArray WalletPublicKey { get; init; }

    private readonly IEnumerable<MessageRelaxed>? _messages;
}