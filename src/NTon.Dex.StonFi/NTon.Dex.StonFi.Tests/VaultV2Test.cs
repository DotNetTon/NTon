using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Dex.StonFi.TLB;
using NTon.Wallets.Tests.Mocks;

namespace NTon.Dex.StonFi.Tests;

public class VaultV2Test : WalletTransferAssert
{
    private readonly StonFiVaultV2 _vault;
    private readonly Address _address1 = Address.CreateRandom();
    private readonly Address _address2 = Address.CreateRandom();
    public VaultV2Test()
    {
        SourceContract = _vault = new(Wallet.Object, Address.CreateRandom());

        Assert.Equal(Grams.FromCoins(0.2M), SourceContract.DefaultGas);
    }

    [Fact]
    public async Task GetVaultData()
    {
        VaultV2Data result = new()
        {
            OwnerAddress = new MsgAddressStd(Wallet.Object.Address),
            TokenAddress = new MsgAddressStd(_address1),
            RouterAddress = new MsgAddressStd(_address2),
            DepositedAmount = Coins.OneNano
        };
        SetupRunSmcMethod(result);

        VaultV2Data data = await _vault.GetVaultData(TestContext.Current.CancellationToken);

        VerifyRunSmcMethod("get_vault_data");
        Client.VerifyNoOtherCalls();

        Assert.Equal(result, data);
    }
}