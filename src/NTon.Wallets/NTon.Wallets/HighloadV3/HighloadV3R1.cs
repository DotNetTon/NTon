using NTon.Base.TLB.Messages;
using NTon.Crypto.Ed25519;
using NTon.TLB.Cells;
using NTon.TonClient;
using NTon.Wallets.HighloadV3.TLB;

namespace NTon.Wallets.HighloadV3;

/// <summary>
/// https://github.com/ton-blockchain/highload-wallet-contract-v3/tree/main
/// </summary>
/// <param name="client"></param>
/// <param name="keyPair"></param>
public class HighloadV3R1(ITonClient client, Address address, Ed25519KeyPair keyPair, uint walletId = HighloadV3R1.DefaultId)
    : Wallet<ExternalInMsgBody>(client, address, keyPair, walletId)
{
    /// <inheritdoc cref="IWallet.DefaultId" />
    public const uint DefaultId = 0x10AD;
    public override int MaxMultipleTransfers => Cell.MaxRefs;

    private static readonly Cell ContractCode = Cell.FromBase64(Properties.Resources.HighloadV3R1);
    public static async Task<HighloadV3R1> InitAsync(
        ITonClient client,
        Ed25519KeyPair keyPair,
        Workchain workchain = Workchain.Basechain,
        uint walletId = DefaultId,
        CancellationToken cancellationToken = default
    )
    {
        HighloadV3R1 wallet = InitNonexists(client, keyPair, workchain, walletId);
        await wallet.SyncData(cancellationToken).ConfigureAwait(false);

        return wallet;
    }
    public static HighloadV3R1 InitNonexists(
        ITonClient client,
        Ed25519KeyPair keyPair,
        Workchain workchain = Workchain.Basechain,
        uint walletId = DefaultId
    )
    {
        StateInit stateInit = new()
        {
            Code = ContractCode,
            Data = new WalletStorage(keyPair.PublicKey, walletId).ToCell()
        };
        Address address = stateInit.CalculateAddress(workchain);
        HighloadV3R1 wallet = new(client, address, keyPair, walletId)
        {
            DeployStateInit = stateInit,
        };

        return wallet;
    }
    /*public override Task<Message> Deploy()
    {
        uint now = (uint)DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        WalletStorage walletStorage = new(Keys.PublicKey, WalletId);
        Message message = new()
        {
            Info = new ExtInMsgInfo()
            {
                Source = MsgAddress.None,
                Destination = new MsgAddressStd(Address)
            },
            Init = Contract.CreateStateInit(walletStorage),
            Body = new ExternalInMsgBody()
            {
                MsgInner = new()
                {
                    SubWalletId = WalletId,
                    Message = new MessageRelaxed()
                    {
                        Info = new IntMsgInfoRelaxed()
                        {
                            IhrDisabled = true,
                            Bounce = false,
                            Source = MsgAddress.None,
                            Destination = new MsgAddressStd(Address),
                            Value = new CurrencyCollection() { Grams = 100000 },
                            CreatedAt = now
                        }
                    },
                    Mode = MessageMode.PayTransferFeesSeparately | MessageMode.IgnoreAnyErrors,
                    QueryId = new(),
                    CreatedAt = now - 100,
                    Timeout = walletStorage.Timeout
                }
            }.Sign(Keys)
        };

        return SendMessage(message);
    }
    protected override StateInit CreateStateInit()
        => Contract.CreateStateInit(new WalletStorage(Keys.PublicKey, WalletId));*/
    protected override ExternalInMsgBody CreateTransferMessage(IReadOnlyList<IWalletTransfer> transfers)
    {
        throw new NotImplementedException();
    }
}