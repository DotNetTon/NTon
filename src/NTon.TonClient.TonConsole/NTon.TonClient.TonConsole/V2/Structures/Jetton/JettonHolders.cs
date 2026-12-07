using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A list of Jetton's holders.
/// </summary>
/// <remarks>Schema name: #/components/schemas/JettonHolders</remarks>
public readonly record struct JettonHolders
{
    [JsonPropertyName("addresses")]
    public IReadOnlyList<JettonHolder> List { get; init; }

    /// <summary>
    /// The total number of holders.
    /// </summary>
    [JsonPropertyName("total")]
    public uint Total { get; init; }
}