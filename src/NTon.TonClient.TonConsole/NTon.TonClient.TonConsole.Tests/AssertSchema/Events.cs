using NTon.Base.TLB.Currency;
using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests;

public static partial class AssertSchema
{
    public static void AccountEvents(AccountEvents schema)
    {
        Assert.Single(schema.List);
        Assert.Equal(25713146000001UL, schema.NextFrom);
        AccountEvent(schema.List[0]);
    }
    public static void AccountEvent(AccountEvent schema)
    {
        AccountAddress(schema.Account);
        Assert.Single(schema.Actions);
        Assert.Equal(EventId, schema.EventId);
        Assert.Equal(3L, schema.Extra);
        Assert.False(schema.InProgress);
        Assert.False(schema.IsScam);
        Assert.Equal(25713146000001UL, schema.Lt);
        Assert.Equal(1234567890U, schema.Timestamp);
        Action(schema.Actions[0]);
    }
    public static void Event(TonApiEvent schema)
    {
        Assert.Single(schema.Actions);
        Assert.Equal(EventId, schema.EventId);
        Assert.False(schema.InProgress);
        Assert.False(schema.IsScam);
        Assert.Equal(25713146000001UL, schema.Lt);
        Assert.Equal(1234567890U, schema.Timestamp);
        Assert.Single(schema.ValueFlow);
        ValueFlow(schema.ValueFlow[0]);
        Action(schema.Actions[0]);
    }
    public static void ValueFlow(ActionValueFlow schema)
    {
        AccountAddress(schema.Account);
        Assert.Equal(new ValueFlowAmount<Grams>
        {
            IsNegative = false,
            Value = new Grams(80)
        }, schema.Ton);
        Assert.Equal(new Grams(10), schema.Fees);
        Assert.NotNull(schema.Jettons);
        Assert.Single(schema.Jettons);
        ValueFlowJetton(schema.Jettons[0]);
    }
    public static void ValueFlowJetton(ActionValueFlow.Jetton schema)
    {
        AccountAddress(schema.Account);
        JettonPreview(schema.Preview);
        Assert.Equal(new ValueFlowAmount<Coins>
        {
            IsNegative = true,
            Value = new Grams(200)
        }, schema.Quantity);
    }
    public static void Action(TonApiAction schema)
    {
        Assert.Single(schema.BaseTransactions);
        Assert.Equal(EventId, schema.BaseTransactions[0]);
        Assert.Equal(TonApiActionStatus.Ok, schema.Status);
        Assert.Equal(TonApiActionType.TonTransfer, schema.Type);
        ActionSimplePreview(schema.SimplePreview);
        AuctionBidAction(schema.AuctionBid);
        ContractDeployAction(schema.ContractDeploy);
        DepositStakeAction(schema.DepositStake);
        DomainRenewAction(schema.DomainRenew);
        ElectionsDepositStakeAction(schema.ElectionsDepositStake);
        ElectionsRecoverStakeAction(schema.ElectionsRecoverStake);
        ExtraCurrencyTransferAction(schema.ExtraCurrencyTransfer);
        InscriptionMintAction(schema.InscriptionMint);
        InscriptionTransferAction(schema.InscriptionTransfer);
        JettonBurnAction(schema.JettonBurn);
        JettonMintAction(schema.JettonMint);
        JettonSwapAction(schema.JettonSwap);
        JettonTransferAction(schema.JettonTransfer);
        NftItemTransferAction(schema.NftItemTransfer);
        NftPurchaseAction(schema.NftPurchase);
        SmartContractAction(schema.SmartContractExec);
        SubscriptionAction(schema.Subscribe);
        TonTransferAction(schema.TonTransfer);
        UnSubscriptionAction(schema.UnSubscribe);
        WithdrawStakeAction(schema.WithdrawStake);
        WithdrawStakeRequestAction(schema.WithdrawStakeRequest);
    }
    public static void ActionSimplePreview(ActionSimplePreview schema)
    {
        Assert.Equal("Ton Transfer", schema.Name);
        Assert.Equal("Transferring 5 Ton", schema.Description);
        Assert.Equal("string", schema.ActionImage);
        Assert.Equal("5 Ton", schema.Value);
        Assert.Equal("string", schema.ValueImage);
        Assert.Single(schema.Accounts);
        AccountAddress(schema.Accounts[0]);
    }
    public static void AuctionBidAction(AuctionBidAction? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(TonApiAuctionType.DnsTon, schema.Value.AuctionType);
        Price(schema.Value.Amount);
        NftItem(schema.Value.Nft);
        AccountAddress(schema.Value.Bidder);
        AccountAddress(schema.Value.Auction);
    }
    public static void ContractDeployAction(ContractDeployAction? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(Address, schema.Value.Address);
        Assert.Equal(2, schema.Value.Interfaces.Count);
        Assert.Equal("nft_item", schema.Value.Interfaces[0]);
        Assert.Equal("nft_royalty", schema.Value.Interfaces[1]);
    }
    public static void DepositStakeAction(DepositStakeAction? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new Coins(1660050553), schema.Value.Amount);
        AccountAddress(schema.Value.Staker);
        AccountAddress(schema.Value.Pool);
        Assert.Equal(PoolImplementationType.Whales, schema.Value.Implementation);
    }
    public static void DomainRenewAction(DomainRenewAction? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal("vasya.ton", schema.Value.Domain);
        Assert.Equal(Address, schema.Value.ContractAddress);
        AccountAddress(schema.Value.Renewer);
    }
    public static void ElectionsDepositStakeAction(ElectionsDepositStakeAction? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new Coins(1660050553), schema.Value.Amount);
        AccountAddress(schema.Value.Staker);
    }
    public static void ElectionsRecoverStakeAction(ElectionsRecoverStakeAction? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new Coins(1660050553), schema.Value.Amount);
        AccountAddress(schema.Value.Staker);
    }
    public static void ExtraCurrencyTransferAction(ExtraCurrencyTransferAction? schema)
    {
        Assert.NotNull(schema);
        AccountAddress(schema.Value.Sender);
        AccountAddress(schema.Value.Recipient);
        Assert.Equal(new Coins(1000000000), schema.Value.Amount);
        Assert.Equal("Hi! This is your salary. \nFrom accounting with love.", schema.Value.Comment);
        EncryptedComment(schema.Value.EncryptedComment);
        EcPreview(schema.Value.Currency);
    }
    public static void InscriptionMintAction(InscriptionMintAction? schema)
    {
        Assert.NotNull(schema);
        AccountAddress(schema.Value.Recipient);
        Assert.Equal(new Coins(123456789), schema.Value.Amount);
        Assert.Equal(InscriptionType.Ton20, schema.Value.Type);
        Assert.Equal("nano", schema.Value.Ticker);
        Assert.Equal(9, schema.Value.Decimals);
    }
    public static void InscriptionTransferAction(InscriptionTransferAction? schema)
    {
        Assert.NotNull(schema);
        AccountAddress(schema.Value.Sender);
        AccountAddress(schema.Value.Recipient);
        Assert.Equal(new Coins(123456789), schema.Value.Amount);
        Assert.Equal("Hi! This is your salary. \nFrom accounting with love.", schema.Value.Comment);
        Assert.Equal(InscriptionType.Ton20, schema.Value.Type);
        Assert.Equal("nano", schema.Value.Ticker);
        Assert.Equal(9, schema.Value.Decimals);
    }
    public static void JettonBurnAction(JettonBurnAction? schema)
    {
        Assert.NotNull(schema);
        AccountAddress(schema.Value.Sender);
        Assert.Equal(JettonWalletAddress, schema.Value.SendersWallet);
        Assert.Equal(new Coins(1000000000), schema.Value.Amount);
        JettonPreview(schema.Value.Jetton);
    }
    public static void JettonMintAction(JettonMintAction? schema)
    {
        Assert.NotNull(schema);
        AccountAddress(schema.Value.Recipient);
        Assert.Equal(JettonWalletAddress, schema.Value.RecipientsWallet);
        Assert.Equal(new Coins(1000000000), schema.Value.Amount);
        JettonPreview(schema.Value.Jetton);
    }
    public static void JettonSwapAction(JettonSwapAction? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(TonApiDexType.StonFi, schema.Value.Dex);
        Assert.Equal(new Coins(1660050553), schema.Value.AmountIn);
        Assert.Equal(new Coins(1660050553), schema.Value.AmountOut);
        Assert.Equal(new Grams(1000000000), schema.Value.TonIn);
        Assert.Equal(new Grams(2000000000), schema.Value.TonOut);
        AccountAddress(schema.Value.UserWallet);
        AccountAddress(schema.Value.Router);
        JettonPreview(schema.Value.JettonMasterIn);
        JettonPreview(schema.Value.JettonMasterOut);
    }
    public static void JettonTransferAction(JettonTransferAction? schema)
    {
        Assert.NotNull(schema);
        AccountAddress(schema.Value.Sender);
        AccountAddress(schema.Value.Recipient);
        Assert.Equal(JettonWalletAddress, schema.Value.SendersWallet);
        Assert.Equal(JettonWalletAddress, schema.Value.RecipientsWallet);
        Assert.Equal(new Coins(1000000000), schema.Value.Amount);
        Assert.Equal("Hi! This is your salary. \nFrom accounting with love.", schema.Value.Comment);
        EncryptedComment(schema.Value.EncryptedComment);
        Refund(schema.Value.Refund);
        JettonPreview(schema.Value.Jetton);
    }
    public static void NftItemTransferAction(NftItemTransferAction? schema)
    {
        Assert.NotNull(schema);
        AccountAddress(schema.Value.Sender);
        AccountAddress(schema.Value.Recipient);
        Assert.Equal(string.Empty, schema.Value.Nft);
        Assert.Equal("Hi! This is your salary. \nFrom accounting with love.", schema.Value.Comment);
        EncryptedComment(schema.Value.EncryptedComment);
        Assert.Equal(schema.Value.Payload, ByteArray.FromHex("0234de3e21d21b3ee21f31"));
        Refund(schema.Value.Refund);
    }
    public static void NftPurchaseAction(NftPurchaseAction? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(TonApiAuctionType.DnsTon, schema.Value.AuctionType);
        Price(schema.Value.Amount);
        NftItem(schema.Value.Nft);
        AccountAddress(schema.Value.Seller);
        AccountAddress(schema.Value.Buyer);
    }
    public static void SmartContractAction(SmartContractAction? schema)
    {
        Assert.NotNull(schema);
        AccountAddress(schema.Value.Executor);
        AccountAddress(schema.Value.Contract);
        Assert.Equal(new Grams(123456789), schema.Value.TonAttached);
        Assert.Equal("NftTransfer or 0x35d95a12", schema.Value.Operation);
        Assert.Equal("string", schema.Value.Payload);
        Refund(schema.Value.Refund);
    }
    public static void SubscriptionAction(SubscriptionAction? schema)
    {
        Assert.NotNull(schema);
        AccountAddress(schema.Value.Subscriber);
        Assert.Equal(Address, schema.Value.Subscription);
        AccountAddress(schema.Value.Beneficiary);
        Assert.Equal(new Coins(1000000000), schema.Value.Amount);
        Assert.False(schema.Value.Initial);
    }
    public static void TonTransferAction(TonTransferAction? schema)
    {
        Assert.NotNull(schema);
        AccountAddress(schema.Value.Sender);
        AccountAddress(schema.Value.Recipient);
        Assert.Equal(new Coins(123456789), schema.Value.Amount);
        Assert.Equal("Hi! This is your salary. \nFrom accounting with love.", schema.Value.Comment);
        EncryptedComment(schema.Value.EncryptedComment);
        Refund(schema.Value.Refund);
    }
    public static void UnSubscriptionAction(UnSubscriptionAction? schema)
    {
        Assert.NotNull(schema);
        AccountAddress(schema.Value.Subscriber);
        Assert.Equal(Address, schema.Value.Subscription);
        AccountAddress(schema.Value.Beneficiary);
    }
    public static void WithdrawStakeAction(WithdrawStakeAction? schema)
    {
        Assert.NotNull(schema);
        Assert.Equal(new Coins(1660050553), schema.Value.Amount);
        AccountAddress(schema.Value.Staker);
        AccountAddress(schema.Value.Pool);
        Assert.Equal(PoolImplementationType.Whales, schema.Value.Implementation);
    }
    public static void WithdrawStakeRequestAction(WithdrawStakeRequestAction? schema)
    {
        Assert.NotNull(schema);
        Assert.NotNull(schema.Value.Amount);
        Assert.Equal(new Coins(1660050553), schema.Value.Amount);
        AccountAddress(schema.Value.Staker);
        AccountAddress(schema.Value.Pool);
        Assert.Equal(PoolImplementationType.Whales, schema.Value.Implementation);
    }
}