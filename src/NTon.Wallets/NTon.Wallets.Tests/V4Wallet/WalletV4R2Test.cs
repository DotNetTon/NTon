using NTon.Wallets.V4;

namespace NTon.Wallets.Tests.V4Wallet;

public class WalletV4R2Test : WalletV4BaseTest<WalletV4R2>
{
    public WalletV4R2Test() => InitFunc = WalletV4R2.InitAsync;

    [Fact]
    public async Task Address()
    {
        SetupInactive();
        await InitWallet();

        Assert.Equal(Hash.FromHex("8762AE007413E575904EE087E1F2D4110372AA8A4A4F650AFA87BDE13B2B324A"), Wallet.Address.Address);
    }
}