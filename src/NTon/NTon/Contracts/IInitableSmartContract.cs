using NTon.TonClient;

namespace NTon.Contracts;

public interface IInitableSmartContract<T>
    where T : ISmartContract
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="client"><inheritdoc cref="ISmartContract.TonClient" path="/summary"/></param>
    /// <param name="address"><inheritdoc cref="ISmartContract.Address" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the inited smart contract instance.</returns>
    /// <inheritdoc cref="ISmartContract.SyncData(CancellationToken)" path="/exception"/>
    static abstract Task<T> InitAsync(
        ITonClient client,
        IAddress address,
        CancellationToken cancellationToken = default
    );
}