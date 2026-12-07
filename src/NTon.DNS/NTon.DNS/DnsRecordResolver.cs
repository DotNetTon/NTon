using NTon.Base.TLB.Stack;
using NTon.Contracts;
using NTon.DNS.TLB;
using NTon.TLB.Cells;
using NTon.TonClient;
using NTon.Utils;

namespace NTon.DNS;

/// <summary>
/// Represents a class that executes DNS resolution.
/// </summary>
public class DnsRecordResolver
{
    /// <summary>
    /// The resolver method name of a DNS smart contract.
    /// </summary>
    public const string SmcMethod = "dnsresolve";

    /// <summary>
    /// The domain name to resolve.
    /// </summary>
    public string DomainName { get; }

    /// <summary>
    /// The DNS record type to resolve.
    /// </summary>
    public DnsRecordType RecordType { get; }

    private readonly ITonClient _client;
    private readonly IAddress _startResolverAddress;
    private readonly IVmStackValue _recordTypeStackValue;

    /// <summary>
    /// Initializes a new instance of the <see cref="DnsRecordResolver"/> class.
    /// </summary>
    /// <param name="resolverContract">Initial (e.g. root) DNS smart contract.</param>
    /// <param name="domainName"><inheritdoc cref="DomainName" path="/summary"/></param>
    /// <param name="recordType"><inheritdoc cref="RecordType" path="/summary"/></param>
    /// <param name="recordTypeStackValue">The <see cref="IVmStackValue"/> representation of the <paramref name="recordTypeStackValue"/>.</param>
    private DnsRecordResolver(
        ISmartContract resolverContract,
        string domainName,
        DnsRecordType recordType,
        IVmStackValue recordTypeStackValue
    )
    {
        DomainName = domainName;
        RecordType = recordType;
        _client = resolverContract.TonClient;
        _startResolverAddress = resolverContract.Address;
        _recordTypeStackValue = recordTypeStackValue;
    }

    /// <summary>
    /// Resolves all DNS records for the specified domain.
    /// </summary>
    /// <param name="resolverContract">Initial (e.g. root) DNS smart contract.</param>
    /// <param name="domainName"><inheritdoc cref="DomainName" path="/summary"/></param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the resolved DNS records.</returns>
    /// <inheritdoc cref="InitResolve(CancellationToken)"/>
    public static async Task<IReadOnlyDictionary<DnsRecordType, IDnsRecord>> ResolveAll(
        ISmartContract resolverContract,
        string domainName,
        CancellationToken cancellationToken = default
    )
    {
        DnsRecordResolver domainResolver = new(resolverContract, domainName, DnsRecordType.All, VmValueTinyInt.Zero);
        Cell resolveResult = await domainResolver.InitResolve(cancellationToken).ConfigureAwait(false);

        return resolveResult.Load<DnsRecordSet>().ToCategoryDictionary();
    }

    /// <summary>
    /// Resolves a DNS record for the specified domain.
    /// </summary>
    /// <typeparam name="T">The type of DNS record to resolve.</typeparam>
    /// <param name="resolverContract">Initial (e.g. root) DNS smart contract.</param>
    /// <param name="domainName"><inheritdoc cref="DomainName" path="/summary"/></param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the resolved DNS record.</returns>
    /// <inheritdoc cref="InitResolve(CancellationToken)"/>
    public static async Task<T> Resolve<T>(
        ISmartContract resolverContract,
        string domainName,
        CancellationToken cancellationToken = default
    ) where T : ITypedDnsRecord<T>
    {
        DnsRecordResolver domainResolver = new(resolverContract, domainName, T.RecordType, T.RecordTypeStackValue);
        Cell resolveResult = await domainResolver.InitResolve(cancellationToken).ConfigureAwait(false);

        return resolveResult.Load<T>();
    }

    /// <summary>
    /// Executes the resolve method of the initial DNS smart contract.
    /// </summary>
    /// <inheritdoc cref="TonDomainName.ToVmStackValue(string)" path="/exception"/>
    /// <inheritdoc cref="InternalResolve(IAddress, VmValueCellSlice, CancellationToken)"/>
    private Task<Cell> InitResolve(CancellationToken cancellationToken)
        => InternalResolve(_startResolverAddress, TonDomainName.ToVmStackValue(DomainName), cancellationToken);

    /// <summary>
    /// Executes the resolve method of the specified DNS smart contract.
    /// </summary>
    /// <param name="resolverAddress">The address of the DNS smart contract.</param>
    /// <param name="domainSlice">The domain name for resolve.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>
    /// A task that represents the asynchronous operation.
    /// The result of its task contains the <see cref="Cell"/> obtained as a result of executing the resolution method.
    /// </returns>
    /// <exception cref="TonDnsException"/>
    /// <inheritdoc cref="ITonClient.RunSmcMethod(IAddress, string, VmStack?, CancellationToken)" path="/exception"/>
    /// <inheritdoc cref="IVmStackValueCollection.Pop()" path="/exception"/>
    private async Task<Cell> InternalResolve(
        IAddress resolverAddress,
        VmValueCellSlice domainSlice,
        CancellationToken cancellationToken
    )
    {
        VmStack stack = await _client.RunSmcMethod(resolverAddress, SmcMethod, new(
            domainSlice,
            _recordTypeStackValue
        ), cancellationToken);

        if (stack.Count != 2)
            throw new TonDnsException("Failed to resolve the domain. The TON client returned an invalid answer.");

        int domainBitsCount = domainSlice.BitsLength;
        int resultLength = (int)stack.Pop<VmValueTinyInt>().Value;
        VmValueCell? valueCell = stack.PopMaybe<VmValueCell>();

        if (
            valueCell is null ||
            valueCell.Cell.IsEmpty() ||
            resultLength == 0 ||
            resultLength % BitsHelper.BitsInByte != 0 ||
            resultLength > domainBitsCount
        )
        {
            if (RecordType == DnsRecordType.All)
                throw new TonDnsException($"The domain '{DomainName}' doesn't have any DNS records.");

            throw new TonDnsException($"The domain '{DomainName}' doesn't have a DNS record with type {RecordType}.");
        }

        if (resultLength == domainBitsCount || RecordType == DnsRecordType.NextResolver)
            return valueCell.Cell;

        DnsNextResolver nextResolver = valueCell.Cell.Load<DnsNextResolver>();

        return await InternalResolve(
            nextResolver.Resolver,
            domainSlice with { StartBits = domainSlice.StartBits + resultLength },
            cancellationToken
        ).ConfigureAwait(false);
    }
}