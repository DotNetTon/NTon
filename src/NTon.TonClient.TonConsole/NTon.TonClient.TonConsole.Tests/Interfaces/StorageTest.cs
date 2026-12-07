using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class StorageTest : BaseTonApiClientTest
{
    protected StorageApiInterface ApiInterface { get; }
    public StorageTest() => ApiInterface = Api.Storage;

    [Fact]
    public async Task Providers()
    {
        HttpHandler.SetupResponse("StorageProviders");
        IReadOnlyList<StorageProvider> providers = await ApiInterface.Providers(TestContext.Current.CancellationToken);

        AssertRequest(HttpMethod.Get, $"/v2/storage/providers");
        Assert.Single(providers);
        AssertSchema.StorageProvider(providers[0]);
    }
}