using NTon.TonClient.TonConsole.V2;

namespace NTon.TonClient.TonConsole.Tests.Interfaces;

public class MultisigTest : BaseTonApiClientTest
{
    protected MultisigApiInterface ApiInterface { get; }
    public MultisigTest() => ApiInterface = Api.Multisig;

    [Fact]
    public async Task MultisigAccount()
    {
        HttpHandler.SetupResponse("Multisig");
        Multisig multisig = await ApiInterface.MultisigAccount(
            AssertSchema.Address,
            TestContext.Current.CancellationToken
        );

        AssertRequest(HttpMethod.Get, $"/v2/multisig/{AssertSchema.Address.ToFriendlyString()}");
        AssertSchema.Multisig(multisig);
    }
}