using NTon.Base.TLB.AccountInfo;
using NTon.Base.TLB.Config;
using NTon.Contracts;
using NTon.DNS.TLB;
using NTon.TonClient;

namespace NTon.DNS;

/// <summary>
/// Represents a TON DNS resolver smart contract.
/// </summary>
/// <inheritdoc cref="SmartContract(ITonClient, IAddress, AccountStatus)"/>
public class TonDnsResolver(ITonClient client, IAddress address) : SmartContract(client, address), ITonDnsResolver
{
    /// <summary>
    /// <para>Initializes new instance of the root DNS resolver smart contract.</para>
    /// <para>
    /// This method requests the address of the root DNS resolver smart contract from the blockchain config
    /// and creates a new instance of the contract from its address.
    /// </para>
    /// </summary>
    /// <param name="client">The TON client.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the root DNS resolver smart contract.</returns>
    /// <inheritdoc cref="ITonClient.GetConfigParam{T}(CancellationToken)"/>
    public static async Task<TonDnsResolver> InitRootResolver(
        ITonClient client,
        CancellationToken cancellationToken = default
    )
    {
        DNSRootAddress address = await client.GetConfigParam<DNSRootAddress>(cancellationToken).ConfigureAwait(false);

        return new(client, address);
    }
    public Task<T> Resolve<T>(string domainName, CancellationToken cancellationToken = default)
        where T : ITypedDnsRecord<T>
        => DnsRecordResolver.Resolve<T>(this, domainName, cancellationToken);
    public Task<IReadOnlyDictionary<DnsRecordType, IDnsRecord>> ResolveAll(
        string domainName,
        CancellationToken cancellationToken = default
    ) => DnsRecordResolver.ResolveAll(this, domainName, cancellationToken);
}