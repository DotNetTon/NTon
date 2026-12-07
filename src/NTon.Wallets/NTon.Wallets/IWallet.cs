using NTon.Base.TLB.Messages;
using NTon.Contracts;
using NTon.Crypto.Ed25519;

namespace NTon.Wallets;

/// <summary>
/// Exposes a wallet smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/participate/wallets/contracts"/>
public interface IWallet : ISmartContract
{
    /// <summary>
    /// The default wallet ID.
    /// </summary>
    public const uint DefaultId = 698983191;

    /// <summary>
    /// The wallet ID.
    /// <para>Allows to create multiple wallets using the same public key.</para>
    /// </summary>
    uint WalletId { get; }

    /// <summary>
    /// The key pair of the wallet.
    /// </summary>
    Ed25519KeyPair Keys { get; }

    /// <summary>
    /// The maximum number of parallel transfers in a single <see cref="Message">message</see>.
    /// </summary>
    int MaxMultipleTransfers { get; }

    /// <summary>
    /// Make a single transfer.
    /// </summary>
    /// <param name="transfer">The transfer parameters.</param>
    /// <inheritdoc cref="ISmartContract.SendMessage(TLB.ITLBSchema, CancellationToken)"/>
    Task<Message> Transfer(IWalletTransfer transfer, CancellationToken cancellationToken = default);

    /// <summary>
    /// Make a multiple transfer.
    /// </summary>
    /// <param name="transfers">The list of the transfer parameters.</param>
    /// <inheritdoc cref="ISmartContract.SendMessage(TLB.ITLBSchema, CancellationToken)"/>
    /// <exception cref="ArgumentException"/>
    Task<Message> Transfer(IReadOnlyList<IWalletTransfer> transfers, CancellationToken cancellationToken = default);
}