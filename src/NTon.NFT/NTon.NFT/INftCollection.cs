using NTon.Base.TLB;
using NTon.Contracts;
using NTon.NFT.TLB;
using NTon.TLB;
using NTon.Wallets;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.NFT;

/// <summary>
/// Exposes a NFT collection smart contract.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0062-nft-standard.md#nft-collection-smart-contract"/>
public interface INftCollection : IWalletManagedSmartContract
{
    /// <summary>
    /// Returns the <see cref="NftCollectionData">NFT collection data</see>.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the <see cref="NftCollectionData">NFT item data</see>.</returns>
    /// <inheritdoc cref="SmartContract.RunGetMethod(string, VmStack?, CancellationToken)" path="/exception"/>
    /// <inheritdoc cref="NftCollectionData(ref VmStackReader)" path="/exception"/>
    /// <exception cref="InvalidOperationException"/>
    Task<NftCollectionData> GetCollectionData(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the address of a specified NFT item of this collection.
    /// </summary>
    /// <param name="index">The serial number of the NFT item of this collection.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the address of the NFT item.</returns>
    Task<IAddress> GetNftAddressByIndex(NativeUInt256 index, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the royalty parameters of this NFT collection.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the <see cref="INftRoyaltyParams">NFT royalty parameters</see>.</returns>
    Task<INftRoyaltyParams> GetRoyaltyParams(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the full content of the NFT item in format that complies with standard <see href="https://github.com/ton-blockchain/TEPs/blob/master/text/0064-token-data-standard.md">TEP-64</see>.
    /// </summary>
    /// <param name="index">The serial number of the NFT item of this collection.</param>
    /// <param name="individualNftContent">An individual content of this NFT item.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the full content of the NFT item.</returns>
    Task<Any> GetNftContent(
        NativeUInt256 index,
        ITLBSchema individualNftContent,
        CancellationToken cancellationToken = default
    );
}