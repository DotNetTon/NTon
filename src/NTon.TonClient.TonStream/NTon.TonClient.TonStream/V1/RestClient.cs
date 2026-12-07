using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Authentication;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.Json;

namespace NTon.TonClient.TonStream.V1;

public class RestClient
{
    /// <summary>
    /// The version of the TON Stream API.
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

    public static readonly JsonSerializerOptions JsonSettings = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters =
        {
            new LongStringConverter(),
            new ULongStringConverter()
        }
    };
    private static readonly MediaTypeHeaderValue JsonMediaType = new("application/json", Encoding.UTF8.WebName);
    private readonly HttpClient _httpClient;
    private bool _isDisposed;

    /// <summary>
    /// Initializes a new instance of the <see cref="RestClient"/> class with default <see cref="HttpMessageHandler"/>.
    /// </summary>
    /// <param name="version"><inheritdoc cref="Version" path="/summary"/></param>
    /// <param name="networkType"><inheritdoc cref="NetworkType" path="/summary"/></param>
    /// <param name="apiKey"><inheritdoc cref="ApiKey" path="/summary"/></param>
    public RestClient(int version, NetworkType networkType, string? apiKey = null)
        : this(
            GetDefaultHttpHandler(),
            version,
            TonStreamEndPoint.GetUri(apiVersion: version, networkType: networkType),
            apiKey
        ) { }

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
        : this(httpMessageHandler, version, TonStreamEndPoint.GetUri(apiVersion: version, networkType: networkType), apiKey) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="RestClient"/> class.
    /// </summary>
    /// <param name="httpMessageHandler">A message handler for HTTP requests.</param>
    /// <inheritdoc cref="RestClient(int, Uri?, string?)"/>
    public RestClient(HttpMessageHandler httpMessageHandler, int version, Uri server, string? apiKey = null)
    {
        if (server.Scheme != "http" && server.Scheme != "https")
            throw new ArgumentException($"Unknow protocol '{server.Scheme}'.", nameof(server));

        _httpClient = new(httpMessageHandler)
        {
            DefaultRequestVersion = HttpVersion.Version20,
            Timeout = TimeSpan.FromSeconds(30)
        };
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        _httpClient.DefaultRequestHeaders.Add("Accept-Language", "en-US; q=0.5");

        if (!string.IsNullOrEmpty(apiKey))
            _httpClient.DefaultRequestHeaders.Add(TonStreamEndPoint.ApiKeyHeaderName, apiKey);

        Version = version;
        ApiKey = apiKey;
        EndPoint = server;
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
    public virtual Task<T> GetJsonAsync<T>(
        string url,
        UriQueryParams? data = null,
        CancellationToken cancellationToken = default
    ) => RequestJsonAsync<T>(PrepareHttpRequest(HttpMethod.Get, url), cancellationToken);
    public virtual Task<T> PostJsonAsync<T>(
        string url,
        object? data = null,
        CancellationToken cancellationToken = default
    )
    {
        JsonContent? content = null;

        if (data is not null)
            content = JsonContent.Create(data, JsonMediaType, JsonSettings);

        return RequestJsonAsync<T>(PrepareHttpRequest(HttpMethod.Post, url, content), cancellationToken);
    }
    public virtual async Task<T> RequestJsonAsync<T>(
        HttpRequestMessage request,
        CancellationToken cancellationToken = default
    )
    {
        using HttpResponseMessage response = await _httpClient.SendAsync(request, cancellationToken).ConfigureAwait(false);

        if (response.Content.Headers.ContentType?.MediaType != JsonMediaType.MediaType)
        {
            response.EnsureSuccessStatusCode();

            throw new HttpRequestException("Response is not JSON object.", null, response.StatusCode);
        }

        TonStreamApiResponse<T> responseData = await response.Content.ReadFromJsonAsync<TonStreamApiResponse<T>>(
            cancellationToken
        ).ConfigureAwait(false);

        if (!responseData.Success)
        {
            throw new HttpRequestException(
                responseData.Error?.Message ?? "Unknown error",
                null,
                response.StatusCode
            );
        }

        return responseData.Result ?? throw new HttpRequestException(
            "Result is null",
            null,
            response.StatusCode
        );
    }
    protected HttpRequestMessage PrepareHttpRequest(
        HttpMethod method,
        string url,
        HttpContent? content = null
    )
    {
        return new HttpRequestMessage
        {
            Method = method,
            RequestUri = new(EndPoint, url),
            Content = content
        };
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