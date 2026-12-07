using System.Collections.Concurrent;
using NTon.DNS;
using NTon.DNS.TLB;
using NTon.Logging;
using NTon.Utils;

namespace NTon.Adnl.Http;

public class DnsCache(TonDnsResolver resolver, ILoggerFactory? loggerFactory = null)
{
    private readonly ILogger? _logger = loggerFactory?.CreateLogger(nameof(DnsCache));
    private readonly ConcurrentDictionary<string, Lazy<Task<DnsAdnlAddress>>> _cache = [];
    public Task<DnsAdnlAddress> FindAsync(string host, CancellationToken cancellationToken = default)
    {
        var lazyTask = _cache.GetOrAdd(host, k =>
            new Lazy<Task<DnsAdnlAddress>>(() => FetchDataAsync(k, cancellationToken), LazyThreadSafetyMode.ExecutionAndPublication));

        return lazyTask.Value;
    }
    private async Task<DnsAdnlAddress> FetchDataAsync(string host, CancellationToken cancellationToken)
    {
#if DEBUG
        _logger?.Debug($"Resolving host '{host}'.");
#endif

        DnsAdnlAddress adnlAddress = await resolver.Resolve<DnsAdnlAddress>(
            host,
            cancellationToken
        ).ConfigureAwait(false);

#if DEBUG
        _logger?.Debug(
            $"Host '{host}' resolved with ADNL address '{adnlAddress.AdnlAddress.ToString(BytesEncoding.Base64)}'."
        );
#endif

        return adnlAddress;
    }
    public void Remove(string key) => _cache.TryRemove(key, out _);
}