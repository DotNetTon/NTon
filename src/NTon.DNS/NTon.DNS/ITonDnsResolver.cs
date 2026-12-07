using NTon.Contracts;
using NTon.DNS.TLB;

namespace NTon.DNS;

/// <summary>
/// Exposes a TON DNS resolver smart contract.
/// </summary>
public interface ITonDnsResolver : ISmartContract
{
    /// <inheritdoc cref="DnsRecordResolver.ResolveAll(ISmartContract, string, CancellationToken)"/>
    Task<IReadOnlyDictionary<DnsRecordType, IDnsRecord>> ResolveAll(
        string domainName,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="DnsRecordResolver.Resolve{T}(ISmartContract, string, CancellationToken)"/>
    Task<T> Resolve<T>(string domainName, CancellationToken cancellationToken = default)
        where T : ITypedDnsRecord<T>;
}