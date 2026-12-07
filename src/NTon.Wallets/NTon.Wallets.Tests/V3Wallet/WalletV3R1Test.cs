using NTon.Wallets.V3;

namespace NTon.Wallets.Tests.V3Wallet;

public class WalletV3R1Test : WalletV3BaseTest<WalletV3R1>
{
    public WalletV3R1Test() => InitFunc = WalletV3R1.InitAsync;

    [Fact]
    public async Task Address()
    {
        SetupInactive();
        await InitWallet();

        Assert.Equal(Hash.FromHex("570F9CEFA4D890D88720F6FF252B6DC87BDB830EADE89A7EF015DE1082128A7E"), Wallet.Address.Address);
    }

    [Fact]
    public async Task PublicKeyMethodNotSupported()
    {
        SetupActive();

        WalletV3R1 wallet = await InitWallet();
        await Assert.ThrowsAsync<NotSupportedException>(() => wallet.GetPublicKey(TestContext.Current.CancellationToken));
    }
}