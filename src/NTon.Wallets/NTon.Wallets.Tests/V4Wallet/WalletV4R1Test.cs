using NTon.Wallets.V4;

namespace NTon.Wallets.Tests.V4Wallet;

public class WalletV4R1Test : WalletV4BaseTest<WalletV4R1>
{
    public WalletV4R1Test() => InitFunc = WalletV4R1.InitAsync;

    [Fact]
    public async Task Address()
    {
        SetupInactive();
        await InitWallet();

        Assert.Equal(Hash.FromHex("92F1E421AD297BFF392B2AD8A7C95624961F8FE2715B9CF02B2594E8C308A94F"), Wallet.Address.Address);
    }
}