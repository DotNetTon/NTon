using System.Text;
using NTon.Base.TLB;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.DNS.Domain.TLB;
using NTon.DNS.TLB;
using NTon.NFT;
using NTon.TonClient;
using NTon.Wallets;

namespace NTon.DNS.Domain;

public class TelegramUsernameItem : NftItem, ITelegramUsernameItem
{
    /// <remarks>Default is 0.05 TON.</remarks>
    public override Grams DefaultGas { get; set; } = Grams.FromCoins(0.05M);

    /// <inheritdoc/>
    public TelegramUsernameItem(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc/>
    public TelegramUsernameItem(IWallet wallet, IAddress address) : base(wallet, address) { }
    public Task<Message> PlaceBid(Grams bidAmount, CancellationToken cancellationToken = default)
        => SendMessageViaWallet(Any.Empty, bidAmount, cancellationToken);
    public async Task<string> GetFullDomain(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
     "get_full_domain",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadString(Encoding.UTF8);
    }
    public async Task<string> GetTelemintTokenName(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_telemint_token_name",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadString(Encoding.UTF8);
    }
    public async Task<TelemintAuctionState> GetTelemintAuctionState(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_telemint_auction_state",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadVmStackSchema<TelemintAuctionState>();
    }
    public async Task<TelemintAuctionConfig> GetTelemintAuctionConfig(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_telemint_auction_config",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadVmStackSchema<TelemintAuctionConfig>();
    }
    public Task<T> Resolve<T>(string domainName, CancellationToken cancellationToken = default)
        where T : ITypedDnsRecord<T>
        => DnsRecordResolver.Resolve<T>(this, domainName, cancellationToken);
    public Task<IReadOnlyDictionary<DnsRecordType, IDnsRecord>> ResolveAll(
        string domainName,
        CancellationToken cancellationToken = default
    ) => DnsRecordResolver.ResolveAll(this, domainName, cancellationToken);
}