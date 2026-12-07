namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Request params for API method <see cref="NftApiInterface.JettonTransferPayload"/>.
/// </summary>
public readonly record struct JettonTransferPayloadRequest
{
    /// <summary>
    /// The account address.
    /// </summary>
    public IAddress Address { get; init; }

    /// <summary>
    /// The Jetton master address.
    /// </summary>
    public IAddress JettonAddress { get; init; }
}