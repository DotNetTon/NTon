using NTon.Base.TLB.Stack;
using NTon.TWM;

namespace NTon.TonClient.TonCenter.V2;

public partial class TonCenterClient
{
    /// <summary>
    /// Run GET method of smart contract.
    /// </summary>
    /// <param name="request"><inheritdoc cref="RunGetMethodRequest" path="/summary"/></param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains an execution result.</returns>
    /// <seealso href="https://toncenter.com/api/v2/#/run%20method/runGetMethod_post"/>
    public Task<RunGetMethodResult> RunGetMethod(RunGetMethodRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Stack is null)
            throw new ArgumentException("Need to specify stack arguments.", nameof(request));

        return _restClient.PostJsonAsync<RunGetMethodResult>(
            "runGetMethod",
            request,
            cancellationToken
        );
    }
    public async Task<VmStack> RunSmcMethod(
        IAddress address,
        string method,
        VmStack? @params = null,
        CancellationToken cancellationToken = default
    )
    {
        RunGetMethodResult result = await RunGetMethod(new()
        {
            Address = address,
            MethodName = method,
            VmStack = @params
        }, cancellationToken);

        if (result.ExitCode != 0)
        {
            throw new TWMException(
                $"The method '{method}' execution failed with code {result.ExitCode}.",
                (ExitCode)result.ExitCode
            );
        }

        return result.AsStack();
    }
}