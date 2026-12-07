using System.Net;
using NTon.Adnl.Http.TL;

namespace NTon.Adnl.Http.Tests;

public class HttpRequestMessageTest
{
    [Fact]
    public void NativeToAdnlGet()
    {
        HttpRequestMessage request = new()
        {
            Version = HttpVersion.Version11,
            Method = HttpMethod.Get,
            RequestUri = new Uri("http://example.com/resource"),
            Headers =
            {
                { "Header1", "Value1" },
                { "Header2", ["Value2", "Value3"] }
            }
        };

        HttpRequest andlRequest = AdnlHttpClient.GetAdnlHttpRequest(request);

        Assert.NotEqual(Hash.Zero, andlRequest.Id);
        Assert.Equal("HTTP/1.1", andlRequest.HttpVersion);
        Assert.Equal("GET", andlRequest.Method);
        Assert.Equal("/resource", andlRequest.Url);
        Assert.Equal(4, andlRequest.Headers.Count);
        AssertAdnlHeader(andlRequest.Headers[0], "Header1", "Value1");
        AssertAdnlHeader(andlRequest.Headers[1], "Header2", "Value2");
        AssertAdnlHeader(andlRequest.Headers[2], "Header2", "Value3");
        AssertAdnlHeader(andlRequest.Headers[3], "Host", "example.com");
    }

    [Fact]
    public void AdnlToNativeGet()
    {
        HttpResponse response = new()
        {
            StatusCode = 200,
            Reason = "OK",
            HttpVersion = "HTTP/1.1",
            Headers =
            [
                new() { Name = "Content-Length", Value = "100" },
                new() { Name = "Content-Type", Value = "text/html; charset=UTF-8" },
                new() { Name = "Server", Value = "nginx" }
            ],
            NoPayload = false
        };

        HttpResponseMessage httpResponse = AdnlHttpClient.GetHttpResponse(response, new());

        Assert.Equal(HttpStatusCode.OK, httpResponse.StatusCode);
        Assert.Equal("OK", httpResponse.ReasonPhrase);
        Assert.Equal(HttpVersion.Version11, httpResponse.Version);
        Assert.Single(httpResponse.Headers);
        Assert.Contains(httpResponse.Headers.GetValues("Server"), x => x == "nginx");
        Assert.Equal(2, httpResponse.Content.Headers.Count());
        Assert.Contains(httpResponse.Content.Headers.GetValues("Content-Length"), x => x == "100");
        Assert.Contains(httpResponse.Content.Headers.GetValues("Content-Type"), x => x == "text/html; charset=UTF-8");
        Assert.NotNull(httpResponse.Content);
    }
    private static void AssertAdnlHeader(HttpHeader header, string name, string value)
    {
        Assert.Equal(name, header.Name);
        Assert.Equal(value, header.Value);
    }
}