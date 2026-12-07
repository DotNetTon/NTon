using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class UtilitiesTest : BaseTonApiClientTest
{
    protected UtilitiesApiInterface ApiInterface { get; }
    public UtilitiesTest() => ApiInterface = Api.Utilities;

    [Fact]
    public async Task OpenapiJson()
    {
        HttpHandler.SetupResponse("OpenapiJson");
        using Stream stream = await ApiInterface.OpenapiJson(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/openapi.json");
        Assert.Equal(23, stream.Length);
    }

    [Fact]
    public async Task OpenapiYml()
    {
        HttpHandler.SetupResponse("OpenapiYml");
        using Stream stream = await ApiInterface.OpenapiYml(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/openapi.yml");
        Assert.Equal(22, stream.Length);
    }

    [Fact]
    public async Task Status()
    {
        HttpHandler.SetupResponse("ServiceStatus");
        ServiceStatus status = await ApiInterface.Status(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, "/v2/status");
        AssertSchema.ServiceStatus(status);
    }

    [Fact]
    public async Task AddressParse()
    {
        HttpHandler.SetupResponse("AddressInfo");
        AddressInfo addressInfo = await ApiInterface.AddressParse(
            AssertSchema.Address,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/address/{AssertSchema.Address.ToFriendlyString()}/parse");
        AssertSchema.AddressInfo(addressInfo);
    }
}