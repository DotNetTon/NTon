using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.DNS.Domain.TLB;
using NTon.DNS.TLB;
using NTon.NFT;
using NTon.TonClient;

namespace NTon.DNS.Domain;

/// <summary>
/// Exposes a TON DNS item smart contract.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0081-dns-standard.md"/>
public interface ITonDomainItem : INftItem, ITonDnsResolver
{
    /// <summary>
    /// Places a bid to the domain's auction.
    /// </summary>
    /// <param name="bidAmount">The size of the bid.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    /// <inheritdoc cref="ITonClient.SendMessage(Message, CancellationToken)" path="/exception"/>
    Task<Message> PlaceBid(Grams bidAmount, CancellationToken cancellationToken = default);

    /// <summary>
    /// Use for initiate new auction on expired domain.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    /// <inheritdoc cref="ITonClient.SendMessage(Message, CancellationToken)" path="/exception"/>
    Task<Message> ReleaseBalance(Grams bidAmount, CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes a DNS record in the smart contract data.
    /// </summary>
    /// <typeparam name="T">The type of the DNS record.</typeparam>
    /// <param name="dnsRecord">The new DNS record.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    /// <inheritdoc cref="ITonClient.SendMessage(Message, CancellationToken)" path="/exception"/>
    Task<Message> ChangeDnsRecord<T>(T dnsRecord, CancellationToken cancellationToken = default)
        where T : IDnsRecord;

    /// <summary>
    /// Removes a DNS record from the smart contract data.
    /// </summary>
    /// <param name="recordType"><inheritdoc cref="DnsRecordType" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    /// <inheritdoc cref="ITonClient.SendMessage(Message, CancellationToken)" path="/exception"/>
    Task<Message> RemoveDnsRecord(DnsRecordType recordType, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the domain's owner address.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the domain's owner address.</returns>
    /// <inheritdoc cref="ITonClient.RunSmcMethod(IAddress, string, VmStack?, CancellationToken)"/>
    Task<MsgAddress> GetOwnerAddress(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the domain's name.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the domain's name.</returns>
    /// <inheritdoc cref="ITonClient.RunSmcMethod(IAddress, string, VmStack?, CancellationToken)"/>
    Task<string> GetDomainName(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the auction info for this domain.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the auction info.</returns>
    /// <inheritdoc cref="ITonClient.RunSmcMethod(IAddress, string, VmStack?, CancellationToken)"/>
    Task<DomainAuctionInfo> GetAuctionInfo(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the last fill up time.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the last fill up time.</returns>
    /// <inheritdoc cref="ITonClient.RunSmcMethod(IAddress, string, VmStack?, CancellationToken)"/>
    Task<uint> GetLastFillUpTime(CancellationToken cancellationToken = default);
}