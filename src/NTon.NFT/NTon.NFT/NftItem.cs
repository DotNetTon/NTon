using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.NFT.TLB;
using NTon.TonClient;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.NFT;

/// <summary>
/// Represents a NFT item smart contract.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0062-nft-standard.md#nft-item-smart-contract"/>
public class NftItem : WalletManagedSmartContract, INftItem
{
    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public NftItem(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public NftItem(IWallet wallet, IAddress address) : base(wallet, address) { }
    public virtual Task<Message> Transfer(
        IAddress destination,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    )
    {
        return Transfer(new NftTransfer
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            NewOwner = new MsgAddressStd(destination),
            ResponseDestination = new MsgAddressStd(Wallet.Address),
            ForwardAmount = Grams.OneNano
        }, gas, cancellationToken);
    }
    public virtual Task<Message> Transfer(
        NftTransfer request,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    ) => SendMessageViaWallet(request, gas, cancellationToken);
    public virtual Task<Message> GetStaticData(
        ulong? queryId = null,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    )
    {
        return SendMessageViaWallet(new NftGetStaticData
        {
            QueryId = queryId ?? QueryIdGenerator.GetUInt64()
        }, gas, cancellationToken);
    }
    public virtual async Task<NftItemData> GetNftData(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_nft_data",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadVmStackSchema<NftItemData>();
    }
}