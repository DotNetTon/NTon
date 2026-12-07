using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.WebUtilities;

namespace NTon.TonNode.HttpApi;

public class HttpApiExceptionHandler : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken
    )
    {
        httpContext.Response.StatusCode = exception is HttpApiException apiEx
            ? apiEx.StatusCode
            : StatusCodes.Status500InternalServerError;

        await httpContext.Response.WriteAsJsonAsync(new HttpApiResponse
        {
            Success = false,
            Error = new()
            {
                Message = exception.Message
            }
        }, cancellationToken);

        return true;
    }
    public static Task StatusCodePagesHandler(StatusCodeContext context)
    {
        HttpResponse response = context.HttpContext.Response;

        if (response.StatusCode is < 400 or > 599)
            return Task.CompletedTask;

        response.ContentType = "application/json";

        HttpApiResponse apiResponse = new()
        {
            Success = false,
            Error = new()
            {
                Message = ReasonPhrases.GetReasonPhrase(response.StatusCode)
            }
        };

        return response.WriteAsJsonAsync(apiResponse);
    }
}