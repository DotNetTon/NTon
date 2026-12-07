using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Text;
using NTon.DNS.TLB;
using NTon.NFT;
using NTon.TonClient;
using NTon.Wallets;

namespace NTon.DNS.Domain;

/// <inheritdoc/>
/// <remarks>This collection operates with <b>.ton</b> domains.</remarks>
public class TonDomainCollection : NftCollection, ITonDomainCollection
{
    /// <inheritdoc/>
    public TonDomainCollection(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc/>
    public TonDomainCollection(IWallet wallet, IAddress address) : base(wallet, address) { }
    public Task<Message> StartAuction(
        string domainName,
        Grams bidAmount,
        CancellationToken cancellationToken = default
    )
    {
        if (domainName.Length is < 3 or > 126)
            throw new ArgumentOutOfRangeException(nameof(domainName), "The length must be between 4 and 126 characters.");

        if (domainName[0] == '-' || domainName[^1] == '-')
            throw new ArgumentException("The domain name cannot start or end on the symbol '-'.");

        foreach (char c in domainName)
        {
            if (c is not (>= '0' and <= '9' or >= 'a' and <= 'z' or '-'))
                throw new ArgumentException($"The domain name contains the invalid character '{c}'.");
        }

        return SendMessageViaWallet(new TextComment(domainName), bidAmount, cancellationToken);
    }
    public Task<T> Resolve<T>(string domainName, CancellationToken cancellationToken = default)
        where T : ITypedDnsRecord<T>
        => DnsRecordResolver.Resolve<T>(this, domainName, cancellationToken);
    public Task<IReadOnlyDictionary<DnsRecordType, IDnsRecord>> ResolveAll(
        string domainName,
        CancellationToken cancellationToken = default
    ) => DnsRecordResolver.ResolveAll(this, domainName, cancellationToken);

    /// <summary>
    /// <para>Initializes new instance of the <b>.ton</b> domain collection smart contract.</para>
    /// <para>
    /// This method requests the address of this smart contract from the blockchain config
    /// and creates a new instance of the contract from its address.
    /// </para>
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the smart contract instance.</returns>
    /// <inheritdoc cref="DomainCollection(ITonClient, IAddress)"/>
    /// <inheritdoc cref="ITonClient.GetConfigParam{T}(CancellationToken)"/>
    public static async Task<TonDomainCollection> Init(
        ITonClient client,
        CancellationToken cancellationToken = default
    )
    {
        IAddress address = await ResolveAddress(
            client,
            cancellationToken
        ).ConfigureAwait(false);

        return new(client, address);
    }

    /// <inheritdoc cref="Init(ITonClient, CancellationToken)"/>
    /// <inheritdoc cref="DomainCollection(IWallet, IAddress)"/>
    public static async Task<TonDomainCollection> Init(
        IWallet wallet,
        CancellationToken cancellationToken = default
    )
    {
        IAddress address = await ResolveAddress(
            wallet.TonClient,
            cancellationToken
        ).ConfigureAwait(false);

        return new(wallet, address);
    }

    /// <summary>
    /// Resolves this smart contract address.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the smart contract address.</returns>
    /// <inheritdoc cref="DomainCollection(ITonClient, IAddress)"/>
    private static async Task<IAddress> ResolveAddress(ITonClient client, CancellationToken cancellationToken)
    {
        TonDnsResolver rootResolver = await TonDnsResolver.InitRootResolver(
            client,
            cancellationToken
        ).ConfigureAwait(false);
        DnsNextResolver resolverAddress = await rootResolver.Resolve<DnsNextResolver>(
            "ton",
            cancellationToken
        ).ConfigureAwait(false);

        return resolverAddress.Resolver;
    }
}