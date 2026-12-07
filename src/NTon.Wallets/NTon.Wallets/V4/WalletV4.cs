using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Crypto.Ed25519;
using NTon.TLB.Cells;
using NTon.TonClient;
using NTon.Wallets.V4.TLB;

namespace NTon.Wallets.V4;

/// <summary>
/// Represents an abstraction of a wallet V4 smart contract.
/// </summary>
/// <seealso href="https://docs.ton.org/participate/wallets/contracts#wallet-v4"/>
/// <inheritdoc/>
public abstract class WalletV4(ITonClient client, Address address, Ed25519KeyPair keyPair, uint walletId = IWallet.DefaultId)
    : BasicWallet<ExternalInMsgBody, WalletStorage>(client, address, keyPair, walletId)
{
    public override int MaxMultipleTransfers => Cell.MaxRefs;
    protected override ExternalInMsgBody CreateTransferMessage(IReadOnlyList<IWalletTransfer> transfers)
    {
        uint now = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        SimpleTransfer.Transfer[] _transfers = new SimpleTransfer.Transfer[transfers.Count];

        for (int i = 0; i < transfers.Count; i++)
        {
            IWalletTransfer transfer = transfers[i];
            _transfers[i] = new()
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
                Operation = new SimpleTransfer
                {
                    Transfers = _transfers
                }
            }
        }.Sign(Keys);
    }
    protected Task<Message> ProcessOperation(WalletOperation operation, CancellationToken cancellationToken = default)
    {
        uint now = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        return Transfer(new ExternalInMsgBody
        {
            Data = new()
            {
                WalletId = WalletId,
                ValidUntil = now + ValidTimeoutSeconds,
                SeqNo = SeqNo,
                Operation = operation
            }
        }.Sign(Keys), cancellationToken);
    }
    public Task<Message> InstallPlugin(InstallPlugin data, CancellationToken cancellationToken = default)
        => ProcessOperation(data, cancellationToken);
    public Task<Message> RemovePlugin(RemovePlugin data, CancellationToken cancellationToken = default)
        => ProcessOperation(data, cancellationToken);
    public async Task<uint> GetSubWalletId(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_subwallet_id",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadInteger<uint>();
    }
    public async Task<bool> IsPluginInstalled(PluginAddress address, CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "is_plugin_installed",
            address.ToVmStack(),
            cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadBool();
    }
    public async Task<IReadOnlyList<PluginAddress>> GetPluginList(CancellationToken cancellationToken = default)
    {
        VmStack result = await RunGetMethod(
            "get_plugin_list",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);
        VmValueTuple? rows = result.PopMaybe<VmValueTuple>();

        if (rows == null)
            return [];

        List<PluginAddress> addresses = new(rows.Count);

        for (int i = 0; i < rows.Count; i++)
        {
            addresses.Add(
                rows.Pop<VmValueTuple>().LoadVmStackSchema<PluginAddress>()
            );
        }

        return addresses.AsReadOnly();
    }
}