using System.Net.Http.Json;
using System.Text;
using NTon.TonClient.TonCenter.Tests.Mocks;

namespace NTon.TonClient.TonCenter.Tests;

public abstract class BaseTonCenterClientTest<T>
    where T : ITonCenterClient
{
    protected HttpMessageHandlerMock HttpHandler { get; } = new();
    protected T Api { get; set; }
    public BaseTonCenterClientTest() => Api = CreateApiInstance(HttpHandler, NetworkType.Main, "ApiKey");
    protected abstract T CreateApiInstance(HttpMessageHandler handler, NetworkType networkType, string apiKey);
    protected void AssertRequest(
        HttpMethod method,
        string url,
        string? dataResourceName = null,
        Dictionary<string, string>? headers = null
    )
    {
        using HttpRequestMessage? request = HttpHandler.LastRequest;

        Assert.NotNull(request);
        Assert.NotNull(request.RequestUri);
        Assert.Equal(method, request.Method);
        Assert.Equal(url, request.RequestUri.PathAndQuery);

        if (dataResourceName is null)
        {
            Assert.Null(request.Content);
        }
        else
        {
            Assert.NotNull(request.Content);
            JsonContent content = Assert.IsType<JsonContent>(request.Content);

            object resource = Properties.Resources.ResourceManager.GetObject(dataResourceName)
                ?? throw new InvalidOperationException($"Resource '{dataResourceName}' is not set.");

            if (resource is not byte[] bytesArray)
                throw new InvalidOperationException($"Resource '{dataResourceName}' is invalid. File resource needed.");

            string compareData = Encoding.UTF8.GetString(bytesArray);
            using StreamReader stream = new(content.ReadAsStream());
            Assert.Equal(compareData, stream.ReadToEnd());
        }

        if (headers != null)
        {
            foreach (KeyValuePair<string, string> row in headers)
            {
                Assert.True(request.Headers.TryGetValues(row.Key, out IEnumerable<string>? values));
                Assert.Single(values);
                Assert.Equal(row.Value, values.First());
            }
        }
    }
}