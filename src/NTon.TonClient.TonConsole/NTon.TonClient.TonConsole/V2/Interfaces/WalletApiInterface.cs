namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The Wallet service provides a comprehensive set of endpoints for managing and interacting with blockchain wallets.
/// This service is designed to support various wallet operations, including emulation, backup, authentication, and retrieval of wallet-specific data.
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/wallet"/>
public class WalletApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "wallet";

    /// <summary>
    /// Account verification and token issuance.
    /// </summary>
    /// <param name="proof"><inheritdoc cref="V2.TonConnectProof" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the auth token.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Wallet-tonConnectProof"/>
    public async Task<ReadOnlyMemory<byte>> TonConnectProof(
        TonConnectProof proof,
        CancellationToken cancellationToken = default
    )
    {
        TonConnectAuthToken response = await PostJsonAsync<TonConnectAuthToken>(
            "auth/proof",
            proof,
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.Token;
    }

    /// <summary>
    /// Get account seqno.
    /// </summary>
    /// <param name="address">The account address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account seqno.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Wallet-getAccountSeqno"/>
    public async Task<uint> AccountSeqno(IAddress address, CancellationToken cancellationToken = default)
    {
        AccountSeqno response = await GetJsonAsync<AccountSeqno>(
            $"{address.ToFriendlyString()}/seqno",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.SeqNo;
    }

    /// <summary>
    /// Get wallets by public key.
    /// </summary>
    /// <param name="publicKey">The account's public key.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the list of wallets.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Wallet-getWalletsByPublicKey"/>
    public async Task<IReadOnlyList<TonApiAccount>> WalletsByPublicKey(
        ReadOnlyMemory<byte> publicKey,
        CancellationToken cancellationToken = default
    )
    {
        Accounts response = await RestClient.GetJsonAsync<Accounts>(
            $"pubkeys/{Convert.ToHexString(publicKey.Span)}/wallets",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Emulate sending message to blockchain.
    /// </summary>
    /// <param name="request"><inheritdoc cref="EmulateMessageToWalletRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the emulated message.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Wallet-emulateMessageToWallet"/>
    public Task<MessageConsequences> EmulateMessageToWallet(
        EmulateMessageToWalletRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return PostJsonAsync<MessageConsequences>(
            "emulate",
            request.Data,
            request.GetHeaders(),
            cancellationToken
        );
    }
}