using System.Net;

namespace NTon.TonClient.TonConsole.Tests;

public class TonApiClientTest : BaseTonApiClientTest
{
    [Fact]
    public void DefaultServer()
    {
        HttpHandler.SetupResponse("ServiceStatus");
        Api.Utilities.Status(TestContext.Current.CancellationToken);

        Assert.NotNull(HttpHandler.LastRequest);
        Assert.NotNull(HttpHandler.LastRequest.RequestUri);
        Assert.Equal("https://tonapi.io/v2/status", HttpHandler.LastRequest.RequestUri.ToString());
        Assert.Equal("wss://tonapi.io/v2/websocket", Api.Streaming.EndPoint.ToString());
    }

    [Fact]
    public void TestNetServer()
    {
        Api = new(HttpHandler, NetworkType.Test);
        HttpHandler.SetupResponse("ServiceStatus");
        Api.Utilities.Status(TestContext.Current.CancellationToken);

        Assert.NotNull(HttpHandler.LastRequest);
        Assert.NotNull(HttpHandler.LastRequest.RequestUri);
        Assert.Equal("https://testnet.tonapi.io/v2/status", HttpHandler.LastRequest.RequestUri.ToString());
        Assert.Equal("wss://testnet.tonapi.io/v2/websocket", Api.Streaming.EndPoint.ToString());
    }

    [Fact]
    public void CustomServer()
    {
        string schemaAndHost = "https://custom.tonapi.io/";
        string unusedPath = "unused_path";

        Api = new(HttpHandler, new Uri(schemaAndHost + unusedPath));
        HttpHandler.SetupResponse("ServiceStatus");
        Api.Utilities.Status(TestContext.Current.CancellationToken);

        Assert.NotNull(HttpHandler.LastRequest);
        Assert.NotNull(HttpHandler.LastRequest.RequestUri);
        Assert.Equal($"https://custom.tonapi.io/v2/status", HttpHandler.LastRequest.RequestUri.ToString());
        Assert.Equal("wss://custom.tonapi.io/v2/websocket", Api.Streaming.EndPoint.ToString());
    }

    [Fact]
    public void HeaderApiKey()
    {
        HttpHandler.SetupResponse("ServiceStatus");
        Api.Utilities.Status(TestContext.Current.CancellationToken);

        Assert.NotNull(HttpHandler.LastRequest);
        Assert.True(HttpHandler.LastRequest.Headers.TryGetValues("Authorization", out IEnumerable<string>? values));
        Assert.Single(values);
        Assert.Equal("Bearer ApiKey", values.First());
    }

    [Fact]
    public async Task JsonErrorResponse()
    {
        string errorText = "Error response";
        int errorCode = 1234567890;
        HttpStatusCode statusCode = HttpStatusCode.NotFound;

        HttpHandler.SetupError(new RestApiError { Message = errorText }, statusCode);
        HttpRequestException e = await Assert.ThrowsAsync<HttpRequestException>(
            () => Api.Blockchain.MasterchainHead(TestContext.Current.CancellationToken)
        );
        Assert.Equal(errorText, e.Message);
        Assert.Equal(statusCode, e.StatusCode);

        HttpHandler.SetupError(new RestApiError { Message = errorText, ErrorCode = errorCode }, statusCode);
        e = await Assert.ThrowsAsync<HttpRequestException>(
            () => Api.Blockchain.MasterchainHead(TestContext.Current.CancellationToken)
        );
        Assert.Equal(errorText + $" ({errorCode})", e.Message);
        Assert.Equal(statusCode, e.StatusCode);
    }

    [Fact]
    public async Task HtmlErrorResponse()
    {
        string errorText = "Response status code does not indicate success: 404 (Not Found).";
        HttpStatusCode statusCode = HttpStatusCode.NotFound;

        HttpHandler.SetupResponseData("<html></html>", statusCode, "text/html");
        HttpRequestException e = await Assert.ThrowsAsync<HttpRequestException>(
            () => Api.Blockchain.MasterchainHead(TestContext.Current.CancellationToken)
        );
        Assert.Equal(errorText, e.Message);
        Assert.Equal(statusCode, e.StatusCode);
    }

    [Fact]
    public async Task PostJsonMediaType()
    {
        HttpHandler.SetupResponse("Accounts");
        await Api.Accounts.Accounts(
            new() { Addresses = [AssertSchema.Address] },
            TestContext.Current.CancellationToken
        );

        Assert.NotNull(HttpHandler.LastRequest);
        StringContent content = Assert.IsType<StringContent>(HttpHandler.LastRequest.Content);
        Assert.Single(content.Headers);
        Assert.NotNull(content.Headers.ContentType);
        Assert.Equal("application/json", content.Headers.ContentType.MediaType);
        Assert.Equal("utf-8", content.Headers.ContentType.CharSet);
    }
}