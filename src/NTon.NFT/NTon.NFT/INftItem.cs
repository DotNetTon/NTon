using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Contracts;
using NTon.NFT.TLB;
using NTon.Wallets;

namespace NTon.NFT;

/// <summary>
/// Exposes a NFT item smart contract.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0062-nft-standard.md#nft-item-smart-contract"/>
public interface INftItem : IWalletManagedSmartContract
{
    /// <summary>
    /// Make a NFT item transfer.
    /// </summary>
    /// <param name="destination">The destination address of the wallet smart contract.</param>
    /// <param name="gas">The amount of TON's that will be used for gas.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    /// <inheritdoc cref="IWallet.Transfer(IWalletTransfer, CancellationToken)" path="/exception"/>
    Task<Message> Transfer(IAddress destination, Grams? gas = null, CancellationToken cancellationToken = default);

    /// <param name="request">The Jettons transfer request.</param>
    /// <inheritdoc cref="Transfer(IAddress, Grams?, CancellationToken)"/>
    Task<Message> Transfer(NftTransfer request, Grams? gas = null, CancellationToken cancellationToken = default);
    Task<Message> GetStaticData(ulong? queryId = null, Grams? gas = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes the GET method of the contract to get the <see cref="NftItemData">NFT item data</see>.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the <see cref="NftItemData">NFT item data</see>.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <inheritdoc cref="NftItemData(ref VmStackReader)" path="/exception"/>
    /// <exception cref="InvalidOperationException"/>
    Task<NftItemData> GetNftData(CancellationToken cancellationToken = default);
}