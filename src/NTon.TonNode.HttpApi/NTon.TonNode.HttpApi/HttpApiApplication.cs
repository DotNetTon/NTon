using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace NTon.TonNode.HttpApi;

public class HttpApiApplication
{
    public WebApplicationBuilder Builder { get; }
    public HttpApiApplication(string[] args) : this(WebApplication.CreateBuilder(args)) { }
    protected HttpApiApplication(WebApplicationBuilder builder)
    {
        Builder = builder;

        builder.Services.AddExceptionHandler<HttpApiExceptionHandler>();
        builder.Services.AddProblemDetails(); // fallback
        builder.Services.AddEndpointsApiExplorer();
        //builder.Services.AddSwaggerGen();

        builder.Services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        });

        builder.Logging.ClearProviders();
        builder.Logging.AddConsole(options =>
        {
            options.FormatterName = "simple";
        });
        builder.Logging.AddSimpleConsole(options =>
        {
            options.TimestampFormat = "[yyyy-MM-dd HH:mm:ss] ";
            options.UseUtcTimestamp = false;
        });
        builder.Logging.SetMinimumLevel(LogLevel.Warning);
    }
    public virtual WebApplication Build()
    {
        WebApplication httpApi = Builder.Build();

        /*if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }*/

        httpApi.UseExceptionHandler();
        httpApi.UseStatusCodePages(HttpApiExceptionHandler.StatusCodePagesHandler);

        return httpApi;
    }
}