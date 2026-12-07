using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/Source</remarks>
public readonly record struct Source
{
    [JsonPropertyName("files")]
    public IReadOnlyList<SourceFile> Files { get; init; }
}