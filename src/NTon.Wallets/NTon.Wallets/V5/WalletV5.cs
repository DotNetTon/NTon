using NTon.Base.TLB.Messages;
using NTon.Base.TLB.OutActions;
using NTon.Base.TLB.Stack;
using NTon.Crypto.Ed25519;
using NTon.TonClient;
using NTon.Wallets.V5.TLB;

namespace NTon.Wallets.V5;

/// <summary>
/// Represents an abstraction of a wallet V5 smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/participate/wallets/contracts#wallet-v5"/>
/// <inheritdoc/>
public abstract class WalletV5(ITonClient client, Address address, Ed25519KeyPair keyPair, uint walletId = WalletV5.DefaultId)
    : BasicWallet<ExternalMsgSigned, WalletStorage>(client, address, keyPair, walletId)
{
    /// <inheritdoc cref="IWallet.DefaultId" />
    public const uint DefaultId = 2147483409;
    public override int MaxMultipleTransfers => 255;
    protected override ExternalMsgSigned CreateTransferMessage(IReadOnlyList<IWalletTransfer> transfers)
    {
        uint now = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        ActionSendMsg[] _transfers = new ActionSendMsg[transfers.Count];

        for (int i = 0; i < transfers.Count; i++)
        {
            IWalletTransfer transfer = transfers[i];

            if (!transfer.Mode.HasFlag(MessageMode.IgnoreAnyErrors))
            {
                throw new ArgumentException(
                    $"External message must have {MessageMode.IgnoreAnyErrors} mode.",
                    nameof(transfers)
                );
            }

            _transfers[i] = new()
            {
                Mode = transfer.Mode,
                OutMessage = transfer.CreateMessage(now)
            };
        }

        return new ExternalMsgSigned
        {
            Request = new()
            {
                WalletId = WalletId,
                ValidUntil = now + ValidTimeoutSeconds,
                SeqNo = SeqNo,
                Data = new()
                {
                    OutActions = new() { Actions = _transfers }
                }
            }
        }.Sign(Keys);
    }
    public async Task<bool> IsSignatureAllowed(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "is_signature_allowed",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadBool();
    }
    public async Task<uint> GetSubWalletId(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_subwallet_id",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadInteger<uint>();
    }
}