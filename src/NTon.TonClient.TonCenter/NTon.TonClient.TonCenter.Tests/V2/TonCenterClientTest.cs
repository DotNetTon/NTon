using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using NTon.TLB.Cells;

namespace NTon.TonClient.TonCenter.Tests.V2;

public class TonCenterClientTest : BaseTonCenterClientV2Test
{
    [Fact]
    public void DefaultServer()
    {
        HttpHandler.SetupResponse("MasterchainInfo");
        Api.GetMasterchainInfo(TestContext.Current.CancellationToken);

        Assert.NotNull(HttpHandler.LastRequest);
        Assert.NotNull(HttpHandler.LastRequest.RequestUri);
        Assert.Equal("https://toncenter.com/api/v2/getMasterchainInfo", HttpHandler.LastRequest.RequestUri.ToString());
    }

    [Fact]
    public void TestNetServer()
    {
        Api = new(HttpHandler, NetworkType.Test);
        HttpHandler.SetupResponse("MasterchainInfo");
        Api.GetMasterchainInfo(TestContext.Current.CancellationToken);

        Assert.NotNull(HttpHandler.LastRequest);
        Assert.NotNull(HttpHandler.LastRequest.RequestUri);
        Assert.Equal("https://testnet.toncenter.com/api/v2/getMasterchainInfo", HttpHandler.LastRequest.RequestUri.ToString());
    }

    [Fact]
    public void CustomServer()
    {
        string schemaAndHost = "https://custom.toncenter.com/api/v2/";
        string unusedPath = "unused_path";

        Api = new(HttpHandler, new Uri(schemaAndHost + unusedPath));
        HttpHandler.SetupResponse("MasterchainInfo");
        Api.GetMasterchainInfo(TestContext.Current.CancellationToken);

        Assert.NotNull(HttpHandler.LastRequest);
        Assert.NotNull(HttpHandler.LastRequest.RequestUri);
        Assert.Equal($"https://custom.toncenter.com/api/v2/getMasterchainInfo", HttpHandler.LastRequest.RequestUri.ToString());
    }

    [Fact]
    public void HeaderApiKey()
    {
        HttpHandler.SetupResponse("MasterchainInfo");
        Api.GetMasterchainInfo(TestContext.Current.CancellationToken);

        Assert.NotNull(HttpHandler.LastRequest);
        Assert.True(HttpHandler.LastRequest.Headers.TryGetValues("X-API-Key", out IEnumerable<string>? values));
        Assert.Single(values);
        Assert.Equal("ApiKey", values.First());
    }

    [Fact]
    public async Task JsonErrorResponse1()
    {
        string errorText = "Error response";
        int errorCode = 1234567890;
        HttpStatusCode statusCode = HttpStatusCode.NotFound;

        HttpHandler.SetupError(new TonCenterResponse { Ok = false, Error = errorText, Code = errorCode }, statusCode);
        HttpRequestException e = await Assert.ThrowsAsync<HttpRequestException>(
            () => Api.GetMasterchainInfo(TestContext.Current.CancellationToken)
        );
        Assert.Equal(errorText, e.Message);
        Assert.Equal(statusCode, e.StatusCode);
    }
    
    [Fact]
    public async Task JsonErrorResponse2()
    {
        string errorText = "Ratelimit exceed";
        int errorCode = 429;
        HttpStatusCode statusCode = HttpStatusCode.NotFound;

        HttpHandler.SetupError(new TonCenterResponse
        {
            Ok = false,
            Result = JsonElement.Parse($"\"{errorText}\""), // set error text to "result"
            Error = string.Empty, // not here
            Code = errorCode
        }, statusCode);
        HttpRequestException e = await Assert.ThrowsAsync<HttpRequestException>(
            () => Api.GetMasterchainInfo(TestContext.Current.CancellationToken)
        );
        Assert.Equal(errorText, e.Message);
        Assert.Equal(statusCode, e.StatusCode);
    }

    [Theory]
    [InlineData("Response status code does not indicate success: 404 (Not Found).", HttpStatusCode.NotFound)]
    [InlineData("Response is not JSON object.", HttpStatusCode.OK)]
    public async Task ErrorResponse(string errorText, HttpStatusCode statusCode)
    {
        HttpHandler.SetupResponseData("<html></html>", statusCode, "text/html");
        HttpRequestException e = await Assert.ThrowsAsync<HttpRequestException>(
            () => Api.GetMasterchainInfo(TestContext.Current.CancellationToken)
        );
        Assert.Equal(errorText, e.Message);
        Assert.Equal(statusCode, e.StatusCode);
    }

    [Fact]
    public async Task PostJsonMediaType()
    {
        HttpHandler.SetupResponse("SendBoCResponse");
        await Api.SendBoC(Cell.Empty.ToBoC(), TestContext.Current.CancellationToken);

        Assert.NotNull(HttpHandler.LastRequest);
        JsonContent content = Assert.IsType<JsonContent>(HttpHandler.LastRequest.Content);
        Assert.Single(content.Headers);
        Assert.NotNull(content.Headers.ContentType);
        Assert.Equal("application/json", content.Headers.ContentType.MediaType);
        Assert.Equal("utf-8", content.Headers.ContentType.CharSet);
    }
}