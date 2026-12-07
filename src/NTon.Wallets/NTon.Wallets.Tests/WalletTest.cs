using NTon.Wallets.Tests.Mocks;

namespace NTon.Wallets.Tests;

public class WalletTest : BaseWalletTest
{
    [Fact]
    public async Task OverflowTransfer()
    {
        WalletMock wallet = new(Client.Object, KeyPair);
        WalletTransfer[] walletTransfers = new WalletTransfer[wallet.MaxMultipleTransfers + 1];

        await Assert.ThrowsAsync<ArgumentException>(
            () => wallet.Transfer(walletTransfers, TestContext.Current.CancellationToken)
        );
    }
}