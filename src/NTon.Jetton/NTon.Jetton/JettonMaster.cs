using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Base.TLB.TokenData;
using NTon.Jetton.TLB;
using NTon.TonClient;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.Jetton;

/// <summary>
/// Represents a Jetton master smart contract.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0074-jettons-standard.md#jetton-master-contract"/>
public class JettonMaster :
    WalletManagedSmartContract,
    IJettonMaster,
    IInitableWalletManagedSmartContract<JettonMaster>
{
    public Coins TotalSupply { get; protected set; } = Coins.Zero;
    public MsgAddress AdminAddress { get; protected set; } = MsgAddress.None;
    public string Symbol { get; protected set; } = string.Empty;
    public string Name { get; protected set; } = string.Empty;
    public string Image { get; protected set; } = string.Empty;
    public string Description { get; protected set; } = string.Empty;
    public int Decimals { get; protected set; } = 9;
    public bool JettonWalletIsValid { get; protected set; }

    /// <inheritdoc cref="WalletManagedSmartContract(ITonClient, IAddress, AccountStatus)"/>
    public JettonMaster(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc cref="WalletManagedSmartContract(IWallet, IAddress, AccountStatus)"/>
    public JettonMaster(IWallet wallet, IAddress address) : base(wallet, address) { }
    public static async Task<JettonMaster> InitAsync(
        ITonClient client,
        IAddress address,
        CancellationToken cancellationToken = default
    )
    {
        JettonMaster jettonMaster = new(client, address);
        await jettonMaster.SyncData(cancellationToken).ConfigureAwait(false);

        return jettonMaster;
    }
    public static async Task<JettonMaster> InitAsync(
        IWallet wallet,
        IAddress address,
        CancellationToken cancellationToken = default
    )
    {
        JettonMaster jettonMaster = new(wallet, address);
        await jettonMaster.SyncData(cancellationToken).ConfigureAwait(false);

        return jettonMaster;
    }

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException"/>
    public override async Task SyncData(CancellationToken cancellationToken = default)
    {
        await base.SyncData(cancellationToken).ConfigureAwait(false);

        if (Status == AccountStatus.Active)
            await GetJettonData(cancellationToken).ConfigureAwait(false);
        else
            throw new InvalidOperationException("Jetton master contract is not exists.");
    }
    public async Task<IJettonWallet> InitJettonWallet(IWallet wallet, CancellationToken cancellationToken = default)
        => await JettonWallet.InitAsync(wallet, this, cancellationToken).ConfigureAwait(false);
    public Task<Message> Mint(
        IAddress toAddress,
        Coins amount,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    )
    {
        Grams gasOrDefault = gas ?? DefaultGas;
        MsgAddress destination = new MsgAddressStd(toAddress);

        return SendMessageViaWallet(new JettonMintV1
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            ToAddress = destination,
            Amount = gasOrDefault - Grams.FromCoins(0.05M),
            MasterMsg = new()
            {
                QueryId = 0,
                Amount = amount,
                From = MsgAddress.None,
                ResponseAddress = destination,
                ForwardAmount = 1000000
            }
        }, gas, cancellationToken);
    }
    public Task<Message> Mint(
        JettonMintV1 request,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    ) => SendMessageViaWallet(request, gas, cancellationToken);
    public Task<Message> ChangeAdmin(
        MsgAddress newAdminAddress,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    )
    {
        return ChangeAdmin(new JettonChangeAdminV1
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            NewAdminAddress = newAdminAddress
        }, gas, cancellationToken);
    }
    public Task<Message> ChangeAdmin(
        JettonChangeAdminV1 request,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    ) => SendMessageViaWallet(request, gas, cancellationToken);
    public Task<Message> ChangeContent(
        TokenMetadata newContent,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    )
    {
        return ChangeContent(new JettonChangeContent
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            NewContent = newContent
        }, gas, cancellationToken);
    }
    public Task<Message> ChangeContent(
        JettonChangeContent request,
        Grams? gas = null,
        CancellationToken cancellationToken = default
    ) => SendMessageViaWallet(request, gas, cancellationToken);
    public virtual Task<Message> TopUp(Grams amount, CancellationToken cancellationToken = default)
        => TopUp(amount, new JettonTopUp { QueryId = QueryIdGenerator.GetUInt64() }, cancellationToken);
    public virtual Task<Message> TopUp(Grams amount, JettonTopUp request, CancellationToken cancellationToken = default)
        => SendMessageViaWallet(request, amount, cancellationToken);
    public async Task<JettonMasterData> GetJettonData(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_jetton_data",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);
        JettonMasterData jettonData = stack.LoadVmStackSchema<JettonMasterData>();

        if (!string.IsNullOrEmpty(jettonData.Content.Uri))
            await jettonData.Content.LoadFromUri(cancellationToken).ConfigureAwait(false);

        TokenMetadata content = jettonData.Content;

        Symbol = content.Symbol;
        Name = content.Name;
        Image = content.Image;
        Description = content.Description;
        Decimals = int.TryParse(content.Decimals, out int decimals)
            ? decimals
            : Coins.DefaultDecimals;
        TotalSupply = jettonData.TotalSupply;
        TotalSupply.Decimals = Decimals;
        AdminAddress = jettonData.AdminAddress;
        JettonWalletIsValid = KnownJettonWallets.Contains(jettonData.JettonWalletCode.GetHash());

        return jettonData;
    }
    public async Task<IAddress> GetWalletAddress(IAddress walletAddress, CancellationToken cancellationToken = default)
    {
        VmStackWriter writer = VmStack.BeginStack();
        writer.StoreCellSlice(new MsgAddressStd(walletAddress));

        VmStack stack = await RunGetMethod(
            "get_wallet_address",
            writer.EndStack(),
            cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadTLBSchema<MsgAddressStd>();
    }
    public Coins CreateCoins(decimal amount) => Coins.FromCoins(amount, Decimals);
    public bool TryCreateCoins(decimal amount, [NotNullWhen(true)] out Coins? coins)
        => Coins.TryFromCoins(amount, out coins, Decimals);
}