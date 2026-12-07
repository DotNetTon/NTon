using NTon.TLB;

namespace NTon.Wallets;

/// <summary>
/// Exposes a <see cref="ITLBSchema">TL-B</see> schema that the wallet smart contract uses for storing data.
/// </summary>
public interface IBasicWalletStorage : ITLBSchema
{
    /// <summary>
    /// The current sequence number value.
    /// </summary>
    public uint SeqNo { get; init; }

    /// <summary>
    /// The public key of an account that owned a wallet.
    /// </summary>
    public Hash PublicKey { get; init; }
}