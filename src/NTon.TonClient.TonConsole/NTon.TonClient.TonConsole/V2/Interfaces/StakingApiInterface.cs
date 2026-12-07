namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The Staking service provides essential endpoints for interacting with staking pools on the network.
/// It allows users to view and manage their participation in various staking pools.
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/staking"/>
public class StakingApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "staking";

    /// <summary>
    /// Gets all pools where account participates.
    /// </summary>
    /// <param name="address">The account address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the account's pools.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Staking-getAccountNominatorsPools"/>
    public async Task<IReadOnlyList<AccountStakingInfo>> AccountNominatorsPools(
        IAddress address,
        CancellationToken cancellationToken = default
    )
    {
        AccountStaking response = await GetJsonAsync<AccountStaking>(
            $"nominator/{address.ToFriendlyString()}/pools",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Gets a stacking pool info.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountInscriptionsRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the stacking pool info.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Staking-getStakingPoolInfo"/>
    public Task<StakingPool> PoolInfo(
        StakingPoolInfoRequest request,
        CancellationToken cancellationToken = default
    )
    {
        return GetJsonAsync<StakingPool>(
            $"pool/{request.Address.ToFriendlyString()}",
            headers: request.GetHeaders(),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Gets a API pool history.
    /// </summary>
    /// <param name="address">The pool address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the API pool history.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Staking-getStakingPoolHistory"/>
    public async Task<IReadOnlyList<ApyHistory>> PoolHistory(
        IAddress address,
        CancellationToken cancellationToken = default
    )
    {
        StakingPoolHistory response = await GetJsonAsync<StakingPoolHistory>(
            $"pool/{address.ToFriendlyString()}/history",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Gets all pools available in network.
    /// </summary>
    /// <param name="request"><inheritdoc cref="StakingPoolsRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the stacking pools.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-Staking-getStakingPools"/>
    public Task<StakingPools> Pools(
        StakingPoolsRequest request = default,
        CancellationToken cancellationToken = default
    ) => GetJsonAsync<StakingPools>("pools", request.GetData(), request.GetHeaders(), cancellationToken);
}