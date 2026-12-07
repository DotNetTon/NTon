using Microsoft.AspNetCore.Http;

namespace NTon.TonNode.HttpApi;

public class HttpApiResponseFilter : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext context,
        EndpointFilterDelegate next
    )
    {
        object? result = await next(context);

        return result switch
        {
            HttpApiResponse => Results.Ok(result),
            IResult => result,
            _ => Results.Ok(new HttpApiResponse { Success = true, Result = result })
        };
    }
}