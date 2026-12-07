using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/SourceFile</remarks>
public readonly record struct SourceFile
{
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    [JsonPropertyName("include_in_command")]
    public bool? IncludeInCommand { get; init; }

    [JsonPropertyName("is_entrypoint")]
    public bool? IsEntryPoint { get; init; }

    [JsonPropertyName("is_std_lib")]
    public bool? IsStdLib { get; init; }

    [JsonPropertyName("name")]
    public string? Name { get; init; }
}