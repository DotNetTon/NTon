using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Shard;
using NTon.TLB.Cells;
using NTon.TonClient.DataStreams;

namespace NTon.TonClient.TonCenter.V2;

public partial class TonCenterClient
{
    /// <summary>
    /// Get basic information about address.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains an information about address.</returns>
    /// <seealso href="https://toncenter.com/api/v2/#/accounts/getAddressInformation_get"/>
    public Task<RawFullAccountState> GetAddressInformation(AccountRequest request, CancellationToken cancellationToken = default)
    {
        return _restClient.GetJsonAsync<RawFullAccountState>(
            request.GetData().ToUrlParams("getAddressInformation"),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get raw TVM cell with <see cref="ShardAccount">shard account</see>.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains a cell.</returns>
    /// <seealso href="https://toncenter.com/api/v2/#/accounts/getShardAccountCell_get"/>
    public async Task<Cell> GetShardAccountCell(AccountRequest request, CancellationToken cancellationToken = default)
    {
        TvmStackCell tvmCell = await _restClient.GetJsonAsync<TvmStackCell>(
            request.GetData().ToUrlParams("getShardAccountCell"),
            cancellationToken: cancellationToken
        );

        return tvmCell.Cell;
    }

    /// <summary>
    /// Get address balance in Grams.
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains an address balance.</returns>
    /// <seealso href="https://toncenter.com/api/v2/#/accounts/getAddressBalance_get"/>
    public Task<Grams> GetAddressBalance(AccountRequest request, CancellationToken cancellationToken = default)
    {
        return _restClient.GetJsonAsync<Grams>(
            request.GetData().ToUrlParams("getAddressBalance"),
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Get address state (active, uninitialized or frozen).
    /// </summary>
    /// <param name="request"><inheritdoc cref="AccountRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains an address state.</returns>
    /// <seealso href="https://toncenter.com/api/v2/#/accounts/getAddressState_get"/>
    public Task<TonCenterAccountState> GetAddressState(AccountRequest request, CancellationToken cancellationToken = default)
    {
        return _restClient.GetJsonAsync<TonCenterAccountState>(
            request.GetData().ToUrlParams("getAddressState"),
            cancellationToken: cancellationToken
        );
    }
    public async Task<ShardAccount> GetShardAccount(IAddress address, CancellationToken cancellationToken = default)
    {
        Cell cell = await GetShardAccountCell(
            new() { Address = address },
            cancellationToken
        ).ConfigureAwait(false);

        return cell.Load<ShardAccount>();
    }
    public IAccountStream GetAccountStream(IAddress address)
        => throw new NotSupportedException("TonCenter doesn't support data streams.");
}