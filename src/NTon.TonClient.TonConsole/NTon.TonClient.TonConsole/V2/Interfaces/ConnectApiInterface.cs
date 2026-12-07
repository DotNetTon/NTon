using NTon.Base.TLB.Messages;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonConsole.V2;

/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/connect"/>
/// <param name="restClient">The REST API client.</param>
public class ConnectApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "tonconnect";

    /// <summary>
    /// Get a payload for further token receipt.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the payload.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Connect-getTonConnectPayload"/>
    public async Task<ByteArray> Payload(CancellationToken cancellationToken = default)
    {
        TonConnectPayload response = await GetJsonAsync<TonConnectPayload>(
            "payload",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.Payload;
    }

    /// <summary>
    /// Get account info by <see cref="StateInit">state init</see>.
    /// </summary>
    /// <param name="stateInit"><see cref="BoC">BoC</see> with account's <see cref="StateInit">state init</see>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account info.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Connect-getAccountInfoByStateInit"/>
    public Task<AccountInfoByStateInit> AccountInfoByStateInit(
        BoC stateInit,
        CancellationToken cancellationToken = default
    )
    {
        return PostJsonAsync<AccountInfoByStateInit>(
            "stateinit",
            new TonConnectStateInit { StateInit = stateInit },
            cancellationToken: cancellationToken
        );
    }

    /// <param name="stateInit">The account's state init.</param>
    /// <inheritdoc cref="AccountInfoByStateInit(BoC, CancellationToken)"/>
    public Task<AccountInfoByStateInit> AccountInfoByStateInit(
        StateInit stateInit,
        CancellationToken cancellationToken = default
    ) => AccountInfoByStateInit(stateInit.ToCell().ToBoC(), cancellationToken);
}