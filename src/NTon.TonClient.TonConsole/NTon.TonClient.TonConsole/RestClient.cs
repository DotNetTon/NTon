using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Authentication;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole;

/// <summary>
/// Represents a REST API client for the TON API service.
/// </summary>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api"/>
public class RestClient : IRestClient
{
    /// <summary>
    /// The version of the TON API.
    /// </summary>
    public int Version { get; }

    /// <summary>
    /// The API key to access for the API.
    /// </summary>
    public string? ApiKey { get; }

    /// <summary>
    /// The endpoint of the API.
    /// </summary>
    public Uri EndPoint { get; }

    /// <inheritdoc cref="HttpClient.Timeout"/>
    public TimeSpan Timeout { get => _httpClient.Timeout; set => _httpClient.Timeout = value; }

    private static readonly MediaTypeHeaderValue JsonMediaType = new("application/json", Encoding.UTF8.WebName);
    private static readonly JsonSerializerOptions JsonSettings = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
    private readonly HttpClient _httpClient;
    private bool _isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="RestClient"/> class with default <see cref="HttpMessageHandler"/>.
    /// </summary>
    /// <param name="version"><inheritdoc cref="Version" path="/summary"/></param>
    /// <param name="networkType"><inheritdoc cref="NetworkType" path="/summary"/></param>
    /// <param name="apiKey"><inheritdoc cref="ApiKey" path="/summary"/></param>
    public RestClient(int version, NetworkType networkType, string? apiKey = null)
        : this(GetDefaultHttpHandler(), version, TonApiEndPoint.GetUri(version, networkType), apiKey) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="RestClient"/> class with default <see cref="HttpMessageHandler"/>.
    /// </summary>
    /// <param name="server">A URI (scheme and host) the API server.</param>
    /// <inheritdoc cref="RestClient(int, NetworkType, string?)"/>
    public RestClient(int version, Uri server, string? apiKey = null)
        : this(GetDefaultHttpHandler(), version, server, apiKey) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="RestClient"/> class.
    /// </summary>
    /// <inheritdoc cref="RestClient(HttpMessageHandler, int, Uri, string?)"/>
    /// <inheritdoc cref="RestClient(int, NetworkType, string?)"/>
    public RestClient(HttpMessageHandler httpMessageHandler, int version, NetworkType networkType, string? apiKey = null)
        : this(httpMessageHandler, version, TonApiEndPoint.GetUri(version, networkType), apiKey) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="RestClient"/> class.
    /// </summary>
    /// <param name="httpMessageHandler">A message handler for HTTP requests.</param>
    /// <inheritdoc cref="RestClient(int, Uri?, string?)"/>
    public RestClient(HttpMessageHandler httpMessageHandler, int version, Uri server, string? apiKey = null)
    {
        _httpClient = new(httpMessageHandler)
        {
            DefaultRequestVersion = HttpVersion.Version30,
            Timeout = TimeSpan.FromSeconds(30)
        };
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        _httpClient.DefaultRequestHeaders.Add("Accept-Language", "en-US; q=0.5");

        if (!string.IsNullOrEmpty(apiKey))
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

        Version = version;
        ApiKey = apiKey;
        EndPoint = new(
            $"{server.GetComponents(UriComponents.Scheme | UriComponents.Host, UriFormat.Unescaped)}/v{version}/"
        );
    }
    private static HttpClientHandler GetDefaultHttpHandler()
    {
        return new HttpClientHandler
        {
            MaxConnectionsPerServer = 2,
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13
        };
    }
    public virtual Task<T?> GetJsonAsync<T>(
        string url,
        UriQueryParams? data = null,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default
    ) => RequestJsonAsync<T>(PrepareHttpRequest(HttpMethod.Get, data.ToUrlParams(url), null, headers), cancellationToken);
    public virtual Task<T?> PostJsonAsync<T>(
        string url,
        object? data = null,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default
    )
    {
        HttpContent? content = null;

        if (data is not null)
            content = new StringContent(JsonSerializer.Serialize(data, JsonSettings), JsonMediaType);

        return RequestJsonAsync<T>(PrepareHttpRequest(HttpMethod.Post, url, content, headers), cancellationToken);
    }
    public virtual async Task PostAsync(
        string url,
        object? data = null,
        Dictionary<string, string>? headers = null,
        CancellationToken cancellationToken = default
    )
    {
        HttpContent? content = null;

        if (data is not null)
            content = new StringContent(JsonSerializer.Serialize(data, JsonSettings), JsonMediaType);

        HttpRequestMessage request = PrepareHttpRequest(HttpMethod.Post, url, content, headers);
        using HttpResponseMessage response = await RequestAsync(request, cancellationToken).ConfigureAwait(false);

        await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
    }
    public virtual async Task<Stream> GetStreamAsync(string requestUri, CancellationToken cancellationToken = default)
    {
        HttpRequestMessage request = new()
        {
            Method = HttpMethod.Get,
            RequestUri = new(EndPoint, requestUri)
        };

        HttpResponseMessage response = await RequestAsync(request, cancellationToken).ConfigureAwait(false);

        return await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
    }
    public virtual async Task<T?> RequestJsonAsync<T>(
        HttpRequestMessage request,
        CancellationToken cancellationToken = default
    )
    {
        using HttpResponseMessage response = await RequestAsync(request, cancellationToken).ConfigureAwait(false);

        return await response.Content.ReadFromJsonAsync<T>(cancellationToken).ConfigureAwait(false);
    }
    public virtual async Task<HttpResponseMessage> RequestAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken = default
    )
    {
        HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

        if (!response.IsSuccessStatusCode)
        {
            try
            {
                if (response.Content.Headers.ContentType?.MediaType == JsonMediaType.MediaType)
                {
                    RestApiError error = await response.Content.ReadFromJsonAsync<RestApiError>(cancellationToken).ConfigureAwait(false);

                    throw new HttpRequestException(error.ToString(), null, response.StatusCode);
                }

                response.EnsureSuccessStatusCode();
            }
            finally
            {
                response.Dispose();
            }
        }

        return response;
    }
    protected HttpRequestMessage PrepareHttpRequest(
        HttpMethod method,
        string url,
        HttpContent? content = null,
        Dictionary<string, string>? headers = null
    )
    {
        HttpRequestMessage request = new()
        {
            Method = method,
            RequestUri = new(EndPoint, url),
            Content = content
        };

        if (headers is not null)
        {
            foreach (KeyValuePair<string, string> kvp in headers)
                request.Headers.Add(kvp.Key, kvp.Value);
        }

        return request;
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
            _httpClient.Dispose();
    }
}