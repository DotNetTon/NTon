using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Authentication;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using NTon.Json;

namespace NTon.TonClient.TonCenter;

/// <summary>
/// Represents a REST API client for the TON API service.
/// </summary>
/// <seealso href="https://docs.tonconsole.com/tonapi/rest-api"/>
public class RestClient : IRestClient
{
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
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters =
        {
            new LongStringConverter(),
            new ULongStringConverter()
        }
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
        : this(GetDefaultHttpHandler(), TonCenterEndPoint.GetUri(version, networkType), apiKey) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="RestClient"/> class with default <see cref="HttpMessageHandler"/>.
    /// </summary>
    /// <param name="server">A URI (scheme and host) the API server.</param>
    /// <inheritdoc cref="RestClient(int, NetworkType, string?)"/>
    public RestClient(Uri server, string? apiKey = null)
        : this(GetDefaultHttpHandler(), server, apiKey) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="RestClient"/> class.
    /// </summary>
    /// <inheritdoc cref="RestClient(HttpMessageHandler, Uri, string?)"/>
    /// <inheritdoc cref="RestClient(int, NetworkType, string?)"/>
    public RestClient(HttpMessageHandler httpMessageHandler, int version, NetworkType networkType, string? apiKey = null)
        : this(httpMessageHandler, TonCenterEndPoint.GetUri(version, networkType), apiKey) { }

    /// <summary>
    /// Initializes a new instance of the <see cref="RestClient"/> class.
    /// </summary>
    /// <param name="httpMessageHandler">A message handler for HTTP requests.</param>
    /// <inheritdoc cref="RestClient(Uri?, string?)"/>
    public RestClient(HttpMessageHandler httpMessageHandler, Uri server, string? apiKey = null)
    {
        _httpClient = new(httpMessageHandler)
        {
            DefaultRequestVersion = HttpVersion.Version30,
            Timeout = TimeSpan.FromSeconds(30)
        };
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        _httpClient.DefaultRequestHeaders.Add("Accept-Language", "en-US; q=0.5");

        if (!string.IsNullOrEmpty(apiKey))
            _httpClient.DefaultRequestHeaders.Add("X-API-Key", apiKey);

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
        
        TonCenterResponse responseData = await response.Content.ReadFromJsonAsync<TonCenterResponse>(
            cancellationToken
        ).ConfigureAwait(false);

        if (responseData.Ok)
        {
            if (responseData.Result is JsonElement jsonElement)
                return jsonElement.Deserialize<T>(JsonSettings)!;

            throw new JsonException("The result isn't JSON element");
        }

        string errorText;

        if (!string.IsNullOrEmpty(responseData.Error))
            errorText = responseData.Error;
        else if (responseData.Result is JsonElement { ValueKind: JsonValueKind.String } jsonElement)
            errorText = jsonElement.ToString();
        else
            errorText = "Unknow error";

        throw new HttpRequestException(errorText, null, response.StatusCode);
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