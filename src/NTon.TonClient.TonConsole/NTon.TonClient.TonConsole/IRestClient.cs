namespace NTon.TonClient.TonConsole;

/// <summary>
/// Exposes a REST API client for the TON API service.
/// </summary>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api"/>
public interface IRestClient : IDisposable
{
    /// <summary>
    /// Sends a GET HTTP request as an asynchronous operation and returns object <typeparamref name="T"/> that is deserialized from the JSON response of this request.
    /// </summary>
    /// <typeparam name="T">The type of the JSON object.</typeparam>
    /// <param name="url">The relative path and query of the API url.</param>
    /// <param name="data">The url params.</param>
    /// <param name="headers">The HTTP headers.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the JSON object <typeparamref name="T"/>.</returns>
    Task<T?> GetJsonAsync<T>(
        string url,
        UriQueryParams? data = null,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a POST HTTP request as an asynchronous operation and returns object <typeparamref name="T"/> that is deserialized from the JSON response of this request.
    /// </summary>
    /// <typeparam name="T">The type of the JSON object.</typeparam>
    /// <param name="url">The relative path and query of the API url.</param>
    /// <param name="data">The object that will be serialized into JSON and sent as the body of a POST HTTP request.</param>
    /// <param name="headers">The HTTP headers.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the JSON object <typeparamref name="T"/>.</returns>
    Task<T?> PostJsonAsync<T>(
        string url,
        object? data = null,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a POST HTTP request as an asynchronous operation.
    /// </summary>
    /// <param name="url">The relative path and query of the API url.</param>
    /// <param name="data">The object that will be serialized into JSON and sent as the body of a POST HTTP request.</param>
    /// <param name="headers">The HTTP headers.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task PostAsync(
        string url,
        object? data = null,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a HTTP request as an asynchronous operation and returns object <typeparamref name="T"/> that is deserialized from the JSON response of this request.
    /// </summary>
    /// /// <returns>A task that represents the asynchronous operation. The result of its task contains the JSON object <typeparamref name="T"/>.</returns>
    /// <inheritdoc cref="HttpClient.SendAsync(HttpRequestMessage, CancellationToken)"/>
    Task<T?> RequestJsonAsync<T>(HttpRequestMessage request, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="HttpClient.GetStreamAsync(string?, CancellationToken)"/>
    Task<Stream> GetStreamAsync(string requestUri, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="HttpClient.SendAsync(HttpRequestMessage, CancellationToken)"/>
    Task<HttpResponseMessage> RequestAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);
}