namespace NTon.TonClient.TonCenter;

/// <summary>
/// Exposes a REST API client for the TON Center service.
/// </summary>
/// <seealso href="https://toncenter.com"/>
public interface IRestClient : IDisposable
{
    /// <summary>
    /// Sends a GET HTTP request as an asynchronous operation and returns object <see cref="{T}"/> that is deserialized from the JSON response of this request.
    /// </summary>
    /// <typeparam name="T">The type of the JSON object.</typeparam>
    /// <param name="url">The relative path and query of the API url.</param>
    /// <param name="data">The url params.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the JSON object <see cref="{T}"/>.</returns>
    Task<T> GetJsonAsync<T>(
        string url,
        UriQueryParams? data = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a POST HTTP request as an asynchronous operation and returns object <see cref="{T}"/> that is deserialized from the JSON response of this request.
    /// </summary>
    /// <typeparam name="T">The type of the JSON object.</typeparam>
    /// <param name="url">The relative path and query of the API url.</param>
    /// <param name="data">The object that will be serialized into JSON and sent as the body of a POST HTTP request.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the JSON object <see cref="{T}"/>.</returns>
    Task<T> PostJsonAsync<T>(
        string url,
        object? data = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a HTTP request as an asynchronous operation and returns object <see cref="{T}"/> that is deserialized from the JSON response of this request.
    /// </summary>
    /// /// <returns>A task that represents the asynchronous operation. The result of its task contains the JSON object <see cref="{T}"/>.</returns>
    /// <inheritdoc cref="HttpClient.SendAsync(HttpRequestMessage, CancellationToken)"/>
    Task<T> RequestJsonAsync<T>(HttpRequestMessage request, CancellationToken cancellationToken = default);
}