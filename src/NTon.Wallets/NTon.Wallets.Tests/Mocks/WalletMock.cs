using NTon.Base.TLB;
using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Currency;
using NTon.Crypto.Ed25519;
using NTon.TLB.Cells;
using NTon.TonClient;

namespace NTon.Wallets.Tests.Mocks;

public class WalletMock : Wallet<Any>
{
    public override int MaxMultipleTransfers => Cell.MaxRefs;
    public WalletMock(ITonClient client, Ed25519KeyPair keyPair)
        : base(client, new Address(Hash.Zero), keyPair, IWallet.DefaultId)
    {
        Balance = Grams.FromCoins(1);
        Status = AccountStatus.Active;
    }
    protected override Any CreateTransferMessage(IReadOnlyList<IWalletTransfer> transfers) => Any.Empty;
    public void SetStatus(AccountStatus status) => Status = status;
}