using NTon.Base.TLB.Messages;
using NTon.Wallets;

namespace NTon.Jetton.Dex;

/// <summary>
/// Exposes an exchange provider for DEX platform.
/// </summary>
public interface IExchangeProvider
{
    /// <summary>
    /// Wallet smart contract from which the exchange will be made.
    /// </summary>
    IWallet Wallet { get; }

    /// <summary>
    /// The Jetton master smart contract of the Asset1.
    /// </summary>
    IJettonMaster Asset1JettonMaster { get; }

    /// <inheritdoc cref="IDexPoolContract"/>
    IDexPoolContract Pool { get; }

    /// <summary>
    /// Swaps Asset0 to Asset1, aka <b>buy</b> operation.
    /// </summary>
    /// <param name="swapParams">The DEX swap parameters.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    Task<Message> SwapAsset0(DexSwapParams swapParams, CancellationToken cancellationToken = default);

    /// <summary>
    /// Swaps Asset1 to Asset0, aka <b>sell</b> operation.
    /// </summary>
    /// <param name="swapParams">The DEX swap parameters.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    Task<Message> SwapAsset1(DexSwapParams swapParams, CancellationToken cancellationToken = default);
}