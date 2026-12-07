using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Contracts;
using NTon.TLB;

namespace NTon.Wallets;

/// <summary>
/// Exposes base functions to interact with an unspecified smart contract via a <see cref="IWallet">wallet</see> contract.
/// </summary>
public interface IWalletManagedSmartContract : ISmartContract
{
    /// <summary>
    /// The instance of the <see cref="IWallet">wallet</see> (v4r2, v5r1 and etc.) smart contract instance.
    /// </summary>
    IWallet Wallet { get; }

    /// <summary>
    /// Indicates that the property <see cref="Wallet"/> is not null.
    /// </summary>
    bool WalletExists { get; }

    /// <summary>
    /// The amount of TONs that will be used to pay for gas.
    /// </summary>
    Grams DefaultGas { get; set; }

    /// <summary>
    /// Sends an <see cref="ExtInMsgInfo">external message</see> to the <see cref="Wallet">wallet</see> that will be forwarded to this smart contract.
    /// </summary>
    /// <param name="gas">The amount of TONs that will be used to pay for gas. If not specified, the <see cref="DefaultGas">default value</see> will be used.</param>
    /// <inheritdoc cref="ISmartContract.SendMessage(ITLBSchema, CancellationToken)"/>
    Task<Message> SendMessageViaWallet(ITLBSchema body, Grams? gas = null, CancellationToken cancellationToken = default);
}