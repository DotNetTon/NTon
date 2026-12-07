using NTon.Base.TLB;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.NFT.TLB;
using NTon.TLB;
using NTon.TonClient;
using NTon.Wallets;
using NativeUInt256 = MissingValues.UInt256;

namespace NTon.NFT;

/// <summary>
/// Represents a NFT collection smart contract.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0062-nft-standard.md#nft-collection-smart-contract"/>
public class NftCollection : WalletManagedSmartContract
{
    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public NftCollection(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public NftCollection(IWallet wallet, IAddress address) : base(wallet, address) { }
    public virtual async Task<NftCollectionData> GetCollectionData(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_collection_data",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadVmStackSchema<NftCollectionData>();
    }
    public virtual async Task<IAddress> GetNftAddressByIndex(
        NativeUInt256 index,
        CancellationToken cancellationToken = default
    )
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreInteger(index);

        VmStack stack = await RunGetMethod(
            "get_nft_address_by_index",
            writer.EndStack(),
            cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadTLBSchema<MsgAddressStd>();
    }
    public virtual async Task<INftRoyaltyParams> GetRoyaltyParams(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "royalty_params",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadVmStackSchema<NftRoyaltyParams>();
    }
    public virtual async Task<Any> GetNftContent(
        NativeUInt256 index,
        ITLBSchema individualNftContent,
        CancellationToken cancellationToken = default
    )
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreInteger(index);
        writer.StoreCell(individualNftContent);

        VmStack result = await RunGetMethod(
            "get_nft_content",
            writer.EndStack(),
            cancellationToken
        ).ConfigureAwait(false);

        return new(result.Pop<VmValueCell>().Cell);
    }
}