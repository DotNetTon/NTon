using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Base.TLB.TokenData;
using NTon.Contracts;
using NTon.Jetton.TLB;
using NTon.TLB;
using NTon.Wallets;

namespace NTon.Jetton;

/// <summary>
/// Exposses a Jetton master smart contract.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0074-jettons-standard.md#jetton-master-contract"/>
public interface IJettonMaster : IWalletManagedSmartContract
{
    /// <inheritdoc cref="JettonMasterData.TotalSupply"/>
    Coins TotalSupply { get; }

    /// <inheritdoc cref="JettonMasterData.AdminAddress"/>
    MsgAddress AdminAddress { get; }

    /// <inheritdoc cref="TokenMetadata.Symbol"/>
    string Symbol { get; }

    /// <inheritdoc cref="TokenMetadata.Name"/>
    string Name { get; }

    /// <inheritdoc cref="TokenMetadata.Image"/>
    string Image { get; }

    /// <inheritdoc cref="TokenMetadata.Description"/>
    string Description { get; }

    /// <inheritdoc cref="TokenMetadata.Decimals"/>
    int Decimals { get; }
    bool JettonWalletIsValid { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="JettonWallet"/> class for this Jetton master smart contract.
    /// </summary>
    /// <param name="wallet">The instance of the <see cref="IWallet">wallet</see> (v4r2, v5r1 and etc.) smart contract of the owner Jetton wallet.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the new instance of the <see cref="JettonWallet"/> class for this Jetton master smart contract.</returns>
    /// <inheritdoc cref="JettonWallet.InitAsync(IWallet, JettonMaster, CancellationToken)" path="/exception"/>
    Task<IJettonWallet> InitJettonWallet(IWallet wallet, CancellationToken cancellationToken = default);

    /// <summary>
    /// Top ups the TON balance of this Jetton master smart contract.
    /// </summary>
    /// <param name="amount">The amount of TONs to top up (include gas).</param>
    /// <inheritdoc cref="IWalletManagedSmartContract.SendMessageViaWallet(ITLBSchema, Grams?, CancellationToken)"/>
    Task<Message> TopUp(Grams amount, CancellationToken cancellationToken = default);

    /// <param name="request">The Jetton top up request.</param>
    /// <inheritdoc cref="TopUp(Grams, CancellationToken)"/>
    Task<Message> TopUp(Grams amount, JettonTopUp request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes the GET method of the contract to get the <see cref="JettonMasterData">Jetton data</see>.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the <see cref="JettonMasterData">Jetton data</see>.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <inheritdoc cref="JettonMasterData(ref VmStackReader)" path="/exception"/>
    /// <exception cref="InvalidOperationException"/>
    Task<JettonMasterData> GetJettonData(CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes the GET method of the contract to get the <see cref="JettonWallet">Jetton wallet</see> address.
    /// </summary>
    /// <param name="walletAddress">Basic <see cref="IWallet">wallet</see> (v4r2, v5r1 and etc.) address.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the <see cref="JettonWallet">Jetton wallet</see> address.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <inheritdoc cref="VmStackReader.Load{T}" path="/exception"/>
    Task<IAddress> GetWalletAddress(IAddress walletAddress, CancellationToken cancellationToken = default);
    Coins CreateCoins(decimal amount);
    bool TryCreateCoins(decimal amount, [NotNullWhen(true)] out Coins? coins);
}