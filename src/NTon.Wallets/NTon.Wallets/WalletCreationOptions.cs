using NTon.Crypto.Ed25519;
using NTon.TonClient;

namespace NTon.Wallets;

/// <summary>
/// Represents options to create an instance of a <see cref="IWallet"/>.
/// </summary>
public record WalletCreationOptions
{
    /// <summary>
    /// The TON client.
    /// </summary>
    public virtual required ITonClient Client { get; init; }

    /// <summary>
    /// The key pair of the wallet.
    /// </summary>
    public virtual required Ed25519KeyPair KeyPair { get; init; }

    /// <inheritdoc cref="NTon.Workchain"/>
    public virtual Workchain Workchain { get; init; } = Workchain.Basechain;

    /// <summary>
    /// The wallet ID.
    /// </summary>
    public virtual uint WalletId { get; init; } = IWallet.DefaultId;
}