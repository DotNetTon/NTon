using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.NFT;
using NTon.TonClient;

namespace NTon.DNS.Domain;

/// <summary>
/// Exposes a TON DNS collection smart contract.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0081-dns-standard.md"/>
public interface ITonDomainCollection : INftCollection, ITonDnsResolver
{
    /// <summary>
    /// Starts a domain auction.
    /// </summary>
    /// <param name="domainName">
    /// The domain name.
    /// For example, to start an auction for the domain "example.ton", you only need to pass "example".
    /// </param>
    /// <param name="bidAmount">The size of the bid.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the message that was sent to the network.</returns>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="ArgumentOutOfRangeException"/>
    /// <inheritdoc cref="ITonClient.SendMessage(Message, CancellationToken)" path="/exception"/>
    Task<Message> StartAuction(
        string domainName,
        Grams bidAmount,
        CancellationToken cancellationToken = default
    );
}