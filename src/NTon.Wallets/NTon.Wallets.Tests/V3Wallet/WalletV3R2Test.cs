using NTon.Wallets.V3;

namespace NTon.Wallets.Tests.V3Wallet;

public class WalletV3R2Test : WalletV3BaseTest<WalletV3R2>
{
    public WalletV3R2Test() => InitFunc = WalletV3R2.InitAsync;

    [Fact]
    public async Task Address()
    {
        SetupInactive();
        await InitWallet();

        Assert.Equal(Hash.FromHex("A71B6330D3C2015CC7F8A439E83C60CB72B3905C3315AACD0E89974A08923AD4"), Wallet.Address.Address);
    }
}