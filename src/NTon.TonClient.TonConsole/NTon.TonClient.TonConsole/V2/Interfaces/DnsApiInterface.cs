namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The DNS service provides access to the <see href="https://dns.ton.org/about.html">TON DNS</see>.
/// This service enables retrieval of detailed information about domain names,
/// including ownership, expiration dates, and associated accounts.
/// DNS is used to map human-readable domain names to blockchain addresses,
/// facilitating interaction with accounts and services on the TON network.
/// </summary>
/// <param name="restClient">The REST API client.</param>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api/dns"/>
public class DnsApiInterface(IRestClient restClient) : ApiInterface(restClient)
{
    protected override string Folder => "dns";

    /// <summary>
    /// Get full information about domain name.
    /// </summary>
    /// <param name="domainName">The domain name with <u>.ton</u> or <u>.t.me</u>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the domain info.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-DNS-getDnsInfo"/>
    public Task<DomainInfo> Info(string domainName, CancellationToken cancellationToken = default)
        => GetJsonAsync<DomainInfo>(domainName.HttpEscape(), cancellationToken: cancellationToken);

    /// <summary>
    /// DNS resolve for domain name.
    /// </summary>
    /// <param name="domainName">The domain name with <u>.ton</u> or <u>.t.me</u>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the DNS record.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-DNS-dnsResolve"/>
    public Task<DnsRecord> Resolve(string domainName, CancellationToken cancellationToken = default)
        => GetJsonAsync<DnsRecord>($"{domainName.HttpEscape()}/resolve", cancellationToken: cancellationToken);

    /// <summary>
    /// Get domain bids.
    /// </summary>
    /// <param name="domainName">The domain name with <u>.ton</u> or <u>.t.me</u>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the domain bids.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-DNS-getDomainBids"/>
    public async Task<IReadOnlyList<DomainBid>> DomainBids(
        string domainName,
        CancellationToken cancellationToken = default
    )
    {
        DomainBids response = await GetJsonAsync<DomainBids>(
            $"{domainName.HttpEscape()}/bids",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }

    /// <summary>
    /// Get all auctions.
    /// </summary>
    /// <param name="domainFilter">Domain filter for current auctions <u>ton</u> or <u>t.me</u>.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the auctions.</returns>
    /// <seealso href="https://tonapi.io/api-v2#operations-DNS-getAllAuctions"/>
    public Task<TonApiAuctions> AllAuctions(string? domainFilter = null, CancellationToken cancellationToken = default)
    {
        UriQueryParams? data = null;

        if (!string.IsNullOrEmpty(domainFilter))
            data = [new("tld", domainFilter)];

        return GetJsonAsync<TonApiAuctions>(
            data.ToUrlParams("auctions"),
            cancellationToken: cancellationToken
        );
    }
}