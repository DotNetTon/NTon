namespace NTon.TonClient.TonConsole;

/// <summary>
/// Represents a REST API interface.
/// </summary>
/// <param name="restClient">The REST API client.</param>
public abstract class ApiInterface(IRestClient restClient)
{
    /// <summary>
    /// The REST API client.
    /// </summary>
    protected IRestClient RestClient { get; } = restClient;

    /// <summary>
    /// The part of a URL path.
    /// </summary>
    protected abstract string Folder { get; }

    /// <inheritdoc cref="IRestClient.GetJsonAsync{T}"/>
    protected virtual Task<T?> GetJsonAsync<T>(
        string url,
        UriQueryParams? data = null,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default
    ) => RestClient.GetJsonAsync<T>($"{Folder}/{url}", data, headers, cancellationToken);

    /// <inheritdoc cref="IRestClient.PostJsonAsync{T}"/>
    protected virtual Task<T?> PostJsonAsync<T>(
        string url,
        object? data = null,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default
    ) => RestClient.PostJsonAsync<T>($"{Folder}/{url}", data, headers, cancellationToken);

    /// <inheritdoc cref="IRestClient.PostAsync"/>
    protected virtual Task PostAsync(
        string url,
        object? data = null,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default
    ) => RestClient.PostAsync($"{Folder}/{url}", data, headers, cancellationToken);

    /// <inheritdoc cref="IRestClient.GetStreamAsync"/>
    protected virtual Task<Stream> GetStreamAsync(string requestUri, CancellationToken cancellationToken = default)
        => RestClient.GetStreamAsync($"{Folder}/{requestUri}", cancellationToken);
}