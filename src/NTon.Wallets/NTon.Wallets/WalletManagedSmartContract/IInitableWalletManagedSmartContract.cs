using NTon.Contracts;

namespace NTon.Wallets;

public interface IInitableWalletManagedSmartContract<T> : IInitableSmartContract<T>
    where T : IWalletManagedSmartContract
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="wallet"><inheritdoc cref="IWalletManagedSmartContract.Wallet" path="/summary"/></param>
    /// <inheritdoc cref="IInitableSmartContract{T}.InitAsync(TonClient.ITonClient, IAddress, CancellationToken)"/>
    static abstract Task<T> InitAsync(
        IWallet wallet,
        IAddress address,
        CancellationToken cancellationToken = default
    );
}