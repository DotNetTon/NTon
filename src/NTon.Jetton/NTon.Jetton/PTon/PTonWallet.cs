using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Jetton.PTon.TLB;
using NTon.TonClient;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.Jetton.PTon;

/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/c9adc9daa034d9b3a2f4efea17bb3721fa2f1388/text/0161-pton-standard.md"/>
public class PTonWallet : JettonWallet
{
    /// <inheritdoc cref="JettonWallet.JettonMaster"/>
    public new PTonMaster JettonMaster { get; }

    /// <inheritdoc cref="JettonWallet(ITonClient, IAddress, JettonMaster)"/>
    public PTonWallet(ITonClient client, IAddress address, PTonMaster jettonMaster)
        : base(client, address, jettonMaster) => JettonMaster = jettonMaster;

    /// <inheritdoc cref="JettonWallet(IWallet, IAddress, JettonMaster)"/>
    public PTonWallet(IWallet wallet, IAddress address, PTonMaster jettonMaster)
        : base(wallet, address, jettonMaster) => JettonMaster = jettonMaster;

    /// <inheritdoc cref="JettonWallet.InitAsync(IWallet, JettonMaster, CancellationToken)"/>
    public static async Task<PTonWallet> InitAsync(
        IWallet wallet,
        PTonMaster jettonMaster,
        CancellationToken cancellationToken = default
    )
    {
        IAddress jettonWalletAddress = await jettonMaster.GetWalletAddress(
            wallet.Address,
            cancellationToken
        ).ConfigureAwait(false);
        PTonWallet jettonWallet = new(wallet, jettonWalletAddress, jettonMaster);

        await jettonWallet.SyncData(cancellationToken).ConfigureAwait(false);

        return jettonWallet;
    }
    public virtual Task<Message> TonTransfer(Grams amount, Grams? gas = null, CancellationToken cancellationToken = default)
    {
        return TonTransfer(new PTonTransfer
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            TonAmount = amount,
            RefundAddress = new MsgAddressStd(Wallet.Address)
        }, gas, cancellationToken);
    }
    public virtual Task<Message> TonTransfer(PTonTransfer request, Grams? gas = null, CancellationToken cancellationToken = default)
        => Wallet.Transfer(CreateTonTransferRequest(request, gas), cancellationToken);
    public IWalletTransfer CreateTonTransferRequest(PTonTransfer request, Grams? gas = null)
    {
        return new WalletTransfer(Address)
        {
            Amount = request.TonAmount + (gas ?? DefaultGas),
            Data = request
        };
    }
}