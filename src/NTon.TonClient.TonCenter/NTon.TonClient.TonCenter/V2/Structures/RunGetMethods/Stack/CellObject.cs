using System.Text.Json.Serialization;

namespace NTon.TonClient.TonCenter.V2;

public readonly struct CellObject
{
    [JsonPropertyName("data")]
    public CellData Data { get; init; }

    [JsonPropertyName("refs")]
    public IReadOnlyList<CellObject> Refs { get; init; }

    [JsonPropertyName("special")]
    public bool Special { get; init; }
}