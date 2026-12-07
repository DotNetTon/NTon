using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Authentication;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NTon.Dex.StonFi.RestApi;

public class StonFiRestClient : IDisposable
{
    /// <summary>
    /// The endpoint of the API.
    /// </summary>
    public Uri EndPoint { get; }

    private static readonly MediaTypeHeaderValue JsonMediaType = new("application/json", Encoding.UTF8.WebName);
    private static readonly JsonSerializerOptions JsonSettings = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
    private readonly HttpClient _httpClient;
    private bool _isDisposed;
    public StonFiRestClient() : this(GetDefaultHttpHandler()) { }
    public StonFiRestClient(HttpMessageHandler httpMessageHandler)
    {
        _httpClient = new(httpMessageHandler)
        {
            DefaultRequestVersion = HttpVersion.Version30,
            Timeout = TimeSpan.FromSeconds(30)
        };
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        _httpClient.DefaultRequestHeaders.Add("Accept-Language", "en-US; q=0.5");

        EndPoint = new("https://api.ston.fi/");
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
                string responseData = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);

                if (response.Content.Headers.ContentType?.MediaType == JsonMediaType.MediaType)
                    throw new HttpRequestException(responseData, null, response.StatusCode);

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