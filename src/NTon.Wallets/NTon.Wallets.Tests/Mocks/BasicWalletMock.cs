using NTon.Base.TLB;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Crypto.Ed25519;
using NTon.TonClient;

namespace NTon.Wallets.Tests.Mocks;

public class BasicWalletMock : BasicWallet<Any, WalletStorageMock>
{
    public uint PublicValidTimeoutInSeconds => ValidTimeoutSeconds;
    public override int MaxMultipleTransfers => throw new NotImplementedException();
    public BasicWalletMock(ITonClient client, Ed25519KeyPair keyPair)
        : base(client, new Address(Hash.Zero), keyPair, IWallet.DefaultId)
    {
        Balance = Grams.FromCoins(1);
        Status = AccountStatus.Active;
    }
    protected override Any CreateTransferMessage(IReadOnlyList<IWalletTransfer> transfers) => Any.Empty;
    public void SetStatus(AccountStatus status) => Status = status;
}