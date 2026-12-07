using System.Text;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.Base.TLB.Text;
using NTon.DNS.Domain.TLB;
using NTon.DNS.TLB;
using NTon.NFT;
using NTon.TonClient;
using NTon.Utils;
using NTon.Wallets;

namespace NTon.DNS.Domain;

/// <summary>
/// Represents a TON DNS item smart contract.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0081-dns-standard.md"/>
public class TonDomainItem : NftItem, ITonDomainItem
{
    /// <remarks>Default is 0.05 TON.</remarks>
    public override Grams DefaultGas { get; set; } = Grams.FromCoins(0.05M);

    /// <inheritdoc/>
    public TonDomainItem(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc/>
    public TonDomainItem(IWallet wallet, IAddress address) : base(wallet, address) { }
    public Task<Message> PlaceBid(Grams bidAmount, CancellationToken cancellationToken = default)
        => SendMessageViaWallet(new TextComment(), bidAmount, cancellationToken);
    public Task<Message> ReleaseBalance(Grams bidAmount, CancellationToken cancellationToken = default)
    {
        return SendMessageViaWallet(new DnsBalanceRelease
        {
            QueryId = QueryIdGenerator.GetUInt64()
        }, bidAmount, cancellationToken);
    }
    public Task<Message> ChangeDnsRecord<T>(T dnsRecord, CancellationToken cancellationToken = default)
        where T : IDnsRecord
    {
        return SendMessageViaWallet(new ChangeDnsRecord
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            Key = dnsRecord.RecordType.ToHash(),
            Value = dnsRecord
        }, cancellationToken: cancellationToken);
    }
    public Task<Message> RemoveDnsRecord(DnsRecordType recordType, CancellationToken cancellationToken = default)
    {
        return SendMessageViaWallet(new ChangeDnsRecord
        {
            QueryId = QueryIdGenerator.GetUInt64(),
            Key = recordType.ToHash()
        }, cancellationToken: cancellationToken);
    }
    public async Task<MsgAddress> GetOwnerAddress(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_editor",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadTLBSchema<MsgAddress>();
    }
    public async Task<string> GetDomainName(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_domain",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadString(Encoding.UTF8);
    }
    public async Task<DomainAuctionInfo> GetAuctionInfo(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_auction_info",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadVmStackSchema<DomainAuctionInfo>();
    }
    public async Task<uint> GetLastFillUpTime(CancellationToken cancellationToken = default)
    {
        VmStack stack = await RunGetMethod(
            "get_last_fill_up_time",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return stack.LoadInteger<uint>();
    }
    public Task<T> Resolve<T>(string domainName, CancellationToken cancellationToken = default)
        where T : ITypedDnsRecord<T>
        => DnsRecordResolver.Resolve<T>(this, domainName, cancellationToken);
    public Task<IReadOnlyDictionary<DnsRecordType, IDnsRecord>> ResolveAll(
        string domainName,
        CancellationToken cancellationToken = default
    ) => DnsRecordResolver.ResolveAll(this, domainName, cancellationToken);
}