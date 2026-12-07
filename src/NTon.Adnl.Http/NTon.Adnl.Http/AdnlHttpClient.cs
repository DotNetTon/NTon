using System.Net;
using NTon.Adnl.Connections;
using NTon.Adnl.DHT;
using NTon.Adnl.Http.TL;
using NTon.Adnl.RLDP;
using NTon.Adnl.TL;
using NTon.TL;

namespace NTon.Adnl.Http;

public class AdnlHttpClient(
    AdnlHttpServer httpServer,
    IAdnlNode peerNode,
    IPEndPoint remoteEndPoint,
    AdnlClientType clientType
) : RldpClient<AdnlHttpClient>(httpServer, peerNode, remoteEndPoint, clientType)
{
    public HttpProxyCapabilities? Capabilities { get; private set; }

    private readonly Lock _syncRoot = new();
    private Task<HttpProxyCapabilities>? _getCapabilitiesTask;
    public async Task<HttpProxyCapabilities> GetCapabilities()
    {
        if (Capabilities is null)
        {
            lock (_syncRoot)
            {
                _getCapabilitiesTask ??= ExecuteQuery<HttpProxyCapabilities>(new HttpProxyGetCapabilities
                {
                    Capabilities = httpServer.Capabilities.Capabilities
                });
            }

            Capabilities = await _getCapabilitiesTask.ConfigureAwait(false);
        }

        return Capabilities;
    }
    public async Task<HttpResponseMessage> SendHttpRequestAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        HttpRequest httpRequest = GetAdnlHttpRequest(request);
        RldpQueryParams queryParams = new(httpRequest);

#if DEBUG
        Logger?.Trace($"Request '{request.RequestUri}'.");
#endif

        HttpResponse httpResponse = await ExecuteRldpQuery<HttpResponse>(
            queryParams,
            cancellationToken
        ).ConfigureAwait(false);

#if DEBUG
        Logger?.Trace($"Header of '{request.RequestUri}' received.");
#endif

        TonHttpContent httpContent = new(this, httpRequest.Id, httpResponse.NoPayload);
        HttpResponseMessage response = GetHttpResponse(httpResponse, request, httpContent);

        return response;
    }
    public static HttpRequest GetAdnlHttpRequest(HttpRequestMessage request)
    {
        string url = string.Empty;

        if (request.RequestUri is not null)
        {
            request.Headers.Host = request.RequestUri.Host;
            url = request.RequestUri.PathAndQuery;
        }

        List<HttpHeader> headers = [];

        foreach (KeyValuePair<string, IEnumerable<string>> header in request.Headers)
        {
            foreach (string headerValue in header.Value)
            {
                headers.Add(new()
                {
                    Name = header.Key,
                    Value = headerValue
                });
            }
        }

        return new()
        {
            Id = Hash.CreateRandom(),
            HttpVersion = $"HTTP/{request.Version}",
            Url = url,
            Method = request.Method.Method,
            Headers = headers
        };
    }
    public static HttpResponseMessage GetHttpResponse(
        HttpResponse response,
        HttpRequestMessage request,
        HttpContent? httpContent = null
    )
    {
        HttpResponseMessage httpResponse = new()
        {
            StatusCode = (HttpStatusCode)response.StatusCode,
            ReasonPhrase = response.Reason,
            Version = Version.Parse(response.HttpVersion.Replace("HTTP/", string.Empty)),
            RequestMessage = request
        };

        if (httpContent is not null)
            httpResponse.Content = httpContent;

        foreach (HttpHeader header in response.Headers)
        {
            if (!httpResponse.Content.Headers.TryAddWithoutValidation(header.Name, header.Value))
                httpResponse.Headers.TryAddWithoutValidation(header.Name, header.Value);
        }

        return httpResponse;
    }
    protected override ITLSchema HandleQuery(ITLSchema request)
    {
        if (request is not IHttpTLSchema)
        {
            throw new DhtException(
                $"The query contains data with the type of '{request.GetType().Name}' " +
                $"that is not assigned by the '{nameof(IHttpTLSchema)}'."
            );
        }

        return request switch
        {
            HttpProxyGetCapabilities getCapabilities => httpServer.Capabilities,
            _ => throw new NotImplementedException($"{nameof(IHttpTLSchema)} {request.GetType().Name}")
        };
    }
    protected override ITLSchema OnRldpQuery(ITLSchema request)
    {
        throw new NotImplementedException();
    }
}