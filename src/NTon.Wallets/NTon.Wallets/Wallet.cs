using NTon.Base.TLB.Messages;
using NTon.Contracts;
using NTon.Crypto.Ed25519;
using NTon.TLB;
using NTon.TonClient;

namespace NTon.Wallets;

/// <summary>
/// Represents an abstraction of a wallet smart contract.
/// </summary>
/// <typeparam name="TMessage">The type of <see cref="ITLBSchema">TL-B</see> schema that the wallet smart contract uses when processing external messages.</typeparam>
/// <param name="client">The TON client.</param>
/// <param name="address">The address of the wallet smart contract.</param>
/// <param name="keyPair">The key pair of the wallet.</param>
/// <param name="walletId">The wallet ID.</param>
/// <seealso href="https://docs.ton.org/participate/wallets/contracts"/>
public abstract class Wallet<TMessage>(ITonClient client, Address address, Ed25519KeyPair keyPair, uint walletId)
    : SmartContract(client, address), IWallet
    where TMessage : ITLBSchema
{
    public uint WalletId { get; } = walletId;
    public Ed25519KeyPair Keys { get; } = keyPair;
    public abstract int MaxMultipleTransfers { get; }
    public virtual Task<Message> Transfer(IWalletTransfer transfer, CancellationToken cancellationToken = default)
        => Transfer(CreateTransferMessage([transfer]), cancellationToken);
    public virtual Task<Message> Transfer(IReadOnlyList<IWalletTransfer> transfers, CancellationToken cancellationToken = default)
    {
        if (transfers.Count > MaxMultipleTransfers)
        {
            throw new ArgumentException(
                $"The maximum number ({MaxMultipleTransfers}) of messages that can be sent in one message has been exceeded."
            );
        }

        return Transfer(CreateTransferMessage(transfers), cancellationToken);
    }

    /// <summary>
    /// Creates a <see cref="ITLBSchema">TL-B</see> schema that the wallet smart contract uses when processing external messages.
    /// </summary>
    /// <param name="transfers">The list of the transfer parameters.</param>
    /// <returns>A <see cref="ITLBSchema">TL-B</see> schema with the specified transfer parameters.</returns>
    protected abstract TMessage CreateTransferMessage(IReadOnlyList<IWalletTransfer> transfers);

    /// <param name="body">The body of the root message.</param>
    /// <inheritdoc cref="IWallet.Transfer(IWalletTransfer, CancellationToken)"/>
    public virtual Task<Message> Transfer(TMessage body, CancellationToken cancellationToken = default)
        => SendMessage(body, cancellationToken);
    public override ITLBSchema GetDeployBody() => CreateTransferMessage([]);
}