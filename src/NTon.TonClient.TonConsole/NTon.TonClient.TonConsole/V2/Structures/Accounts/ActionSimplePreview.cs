using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Shortly describes what this action is about.
/// </summary>
/// <remarks>Schema name: #/components/schemas/ActionSimplePreview</remarks>
public readonly record struct ActionSimplePreview
{
    [JsonPropertyName("accounts")]
    public IReadOnlyList<TonApiAccountAddress> Accounts { get; init; }

    /// <summary>
    /// A link to an image for this particular action.
    /// </summary>
    [JsonPropertyName("action_image")]
    public string? ActionImage { get; init; }

    [JsonPropertyName("description")]
    public string Description { get; init; }

    [JsonPropertyName("name")]
    public string Name { get; init; }

    [JsonPropertyName("value")]
    public string? Value { get; init; }

    /// <summary>
    /// A link to an image that depicts this action's asset.
    /// </summary>
    [JsonPropertyName("value_image")]
    public string? ValueImage { get; init; }
}