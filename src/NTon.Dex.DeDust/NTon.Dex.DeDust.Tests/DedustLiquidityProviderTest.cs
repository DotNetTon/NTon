using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Dex.DeDust.TLB;
using NTon.Jetton;
using NTon.Jetton.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Dex.DeDust.Tests;

public class DedustLiquidityProviderTest : WalletTransferAssert
{
    private readonly IAddress _jettonMasterAddress = Address.CreateRandom();
    private readonly DeDustLiquidityProvider _provider;
    public DedustLiquidityProviderTest()
    {
        JettonMaster jettonMaster = new(Client.Object, _jettonMasterAddress);
        JettonWallet jettonWallet = new(Wallet.Object, Address.CreateRandom(), jettonMaster);
        DeDustJettonVault jettonVault = new(jettonWallet, Address.CreateRandom());
        DeDustNativeVault nativeVault = new(Wallet.Object);
        _provider = new(
            new DeDustFactory(Client.Object),
            nativeVault,
            jettonVault,
            new DeDustPool(Client.Object, Address.CreateRandom()),
            Address.CreateRandom(),
            jettonWallet
        );
        SourceContract = _provider.Pool;
    }

    [Fact]
    public async Task DepositLiquidity()
    {
        Message message = await _provider.DepositLiquidity(new()
        {
            QueryId = 123,
            PoolParams = new PoolParams
            {
                PoolType = PoolType.Volatile,
                Asset0 = Asset.Native,
                Asset1 = new JettonAsset(_jettonMasterAddress)
            },
            Asset0TargetBalance = Coins.FromCoins(1),
            Asset1TargetBalance = Coins.FromCoins(2),
            MinLpAmount = new Coins(1),
            FulfillPayload = new Any(new Coins(123456789)),
            RejectPayload = new Any(new Coins(987654321)),
        }, TestContext.Current.CancellationToken);

        Any any = Assert.IsType<Any>(message.Body);

        Assert.Equal(2, any.SourceCell.Refs.Count);

        MessageRelaxed message1 = any.SourceCell.Refs[0].Load<MessageRelaxed>();
        MessageRelaxed message2 = any.SourceCell.Refs[1].Load<MessageRelaxed>();

        Assert.True(message1.Body.TryCastTo<NativeDepositLiquidity>(out _));
        Assert.True(message2.Body.TryCastTo<JettonTransfer>(out _));
    }
}