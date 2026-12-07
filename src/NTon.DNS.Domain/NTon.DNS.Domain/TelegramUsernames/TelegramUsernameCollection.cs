using NTon.DNS.TLB;
using NTon.NFT;
using NTon.TonClient;
using NTon.Wallets;

namespace NTon.DNS.Domain;

/// <inheritdoc/>
/// <remarks>This collection operates with <b>.t.me</b> domains.</remarks>
public class TelegramUsernameCollection : NftCollection, ITelegramUsernameCollection
{
    /// <inheritdoc/>
    public TelegramUsernameCollection(ITonClient client, IAddress address) : base(client, address) { }

    /// <inheritdoc/>
    public TelegramUsernameCollection(IWallet wallet, IAddress address) : base(wallet, address) { }
    public Task<T> Resolve<T>(string domainName, CancellationToken cancellationToken = default)
        where T : ITypedDnsRecord<T>
        => DnsRecordResolver.Resolve<T>(this, domainName, cancellationToken);
    public Task<IReadOnlyDictionary<DnsRecordType, IDnsRecord>> ResolveAll(
        string domainName,
        CancellationToken cancellationToken = default
    ) => DnsRecordResolver.ResolveAll(this, domainName, cancellationToken);

    /// <summary>
    /// <para>Initializes new instance of the <b>.t.me</b> domain collection smart contract.</para>
    /// <para>
    /// This method requests the address of this smart contract from the blockchain config
    /// and creates a new instance of the contract from its address.
    /// </para>
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the root DNS resolver smart contract.</returns>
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
            "t.me",
            cancellationToken
        ).ConfigureAwait(false);

        return resolverAddress.Resolver;
    }
}