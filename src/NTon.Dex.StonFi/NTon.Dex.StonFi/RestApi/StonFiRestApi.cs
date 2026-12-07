namespace NTon.Dex.StonFi.RestApi;

public class StonFiRestApi : IDisposable
{
    private readonly StonFiRestClient _restClient;
    private bool _isDisposed = false;
    public StonFiRestApi() => _restClient = new();
    public async Task<IReadOnlyList<StonFiPoolInfo>> PoolsByMarket(
        IAddress asset0,
        IAddress asset1,
        CancellationToken cancellationToken = default
    )
    {
        PoolsList response = await _restClient.GetJsonAsync<PoolsList>(
            $"v1/pools/by_market/{asset0.ToFriendlyString()}/{asset1.ToFriendlyString()}",
            cancellationToken: cancellationToken
        ).ConfigureAwait(false);

        return response.List;
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (_isDisposed)
            return;

        _isDisposed = true;

        if (disposing)
            _restClient.Dispose();
    }
}