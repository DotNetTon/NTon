using NTon.Crypto.Ed25519;
using NTon.TLB.Cells;
using NTon.TonClient;
using NTon.Wallets.V3.TLB;

namespace NTon.Wallets.V3;

/// <summary>
/// Represents an abstraction of a wallet V3 smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/participate/wallets/contracts#wallet-v3"/>
/// <inheritdoc/>
public abstract class WalletV3(ITonClient client, Address address, Ed25519KeyPair keyPair, uint walletId = IWallet.DefaultId)
    : BasicWallet<ExternalInMsgBody, WalletStorage>(client, address, keyPair, walletId)
{
    public override int MaxMultipleTransfers => Cell.MaxRefs;
    protected override ExternalInMsgBody CreateTransferMessage(IReadOnlyList<IWalletTransfer> transfers)
    {
        uint now = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        SimpleTransfer.Transfer[] simpleTransfers = new SimpleTransfer.Transfer[transfers.Count];

        for (int i = 0; i < transfers.Count; i++)
        {
            IWalletTransfer transfer = transfers[i];
            simpleTransfers[i] = new()
            {
                Mode = transfer.Mode,
                Data = transfer.CreateMessage(now)
            };
        }

        return new ExternalInMsgBody
        {
            Data = new()
            {
                WalletId = WalletId,
                ValidUntil = now + ValidTimeoutSeconds,
                SeqNo = SeqNo,
                Transfers = simpleTransfers
            }
        }.Sign(Keys);
    }
}