using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Contracts;
using NTon.Jetton.TLB;
using NTon.TLB;
using NTon.Wallets;

namespace NTon.Jetton;

/// <summary>
/// Exposses a Jetton wallet smart contract.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0074-jettons-standard.md#jetton-wallet-smart-contract"/>
public interface IJettonWallet : IWalletManagedSmartContract
{
    /// <summary>
    /// The Jetton master smart contract.
    /// </summary>
    JettonMaster JettonMaster { get; }

    /// <summary>
    /// The Jetton balance on the Jetton wallet.
    /// </summary>
    Coins JettonBalance { get; }
    bool WalletIsValid { get; }

    /// <summary>
    /// Make a Jetton transfer.
    /// </summary>
    /// <param name="destination">The destination address of the wallet smart contract (NOT the address of the Jetton wallet).</param>
    /// <param name="amount">The amount of Jettons to transfer.</param>
    /// <inheritdoc cref="IWalletManagedSmartContract.SendMessageViaWallet(ITLBSchema, Grams?, CancellationToken)"/>
    Task<Message> Transfer(IAddress destination, Coins amount, Grams? gas = null, CancellationToken cancellationToken = default);

    /// <param name="request">The Jettons transfer request.</param>
    /// <inheritdoc cref="Transfer(IAddress, Coins, Grams?, CancellationToken)"/>
    Task<Message> Transfer(JettonTransfer request, Grams? gas = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="request">The Jettons transfer request.</param>
    /// <param name="gas">The amount of TON's that will be used for gas.</param>
    /// <returns></returns>
    IWalletTransfer CreateTransferRequest(JettonTransfer request, Grams? gas = null);

    /// <summary>
    /// 
    /// </summary>
    /// <param name="destination">The destination address of the wallet smart contract (NOT the address of the Jetton wallet).</param>
    /// <param name="amount">The amount of Jettons to transfer.</param>
    /// <param name="gas">The amount of TON's that will be used for gas.</param>
    /// <returns></returns>
    IWalletTransfer CreateTransferRequest(IAddress destination, Coins amount, Grams? gas = null);

    /// <summary>
    /// Burns Jettons.
    /// </summary>
    /// <param name="amount">The amount of Jettons to transfer.</param>
    /// <inheritdoc cref="IWalletManagedSmartContract.SendMessageViaWallet(ITLBSchema, Grams?, CancellationToken)"/>
    Task<Message> Burn(Coins amount, Grams? gas = null, CancellationToken cancellationToken = default);

    /// <param name="request">The Jettons burn request.</param>
    /// <inheritdoc cref="Burn(Coins, Grams?, CancellationToken)"/>
    Task<Message> Burn(JettonBurn request, Grams? gas = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Top ups the TON balance of this Jetton wallet smart contract.
    /// </summary>
    /// <inheritdoc cref="IWalletManagedSmartContract.SendMessageViaWallet(ITLBSchema, Grams?, CancellationToken)"/>
    Task<Message> TopUp(Grams amount, CancellationToken cancellationToken = default);

    /// <param name="request">The Jetton top up request.</param>
    /// <inheritdoc cref="TopUp(Grams, CancellationToken)"/>
    Task<Message> TopUp(Grams amount, JettonTopUp request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes the GET method of the contract to get the Jetton wallet data.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the Jetton wallet data.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <inheritdoc cref="Coins(decimal, int)" path="/exception"/>
    Task<JettonWalletData> GetWalletData(CancellationToken cancellationToken = default);

    /// <inheritdoc cref="IJettonMaster.CreateCoins(decimal)"/>
    Coins CreateCoins(decimal amount);

    /// <inheritdoc cref="IJettonMaster.TryCreateCoins(decimal, out Coins?)"/>
    bool TryCreateCoins(decimal amount, [NotNullWhen(true)] out Coins? coins);
}