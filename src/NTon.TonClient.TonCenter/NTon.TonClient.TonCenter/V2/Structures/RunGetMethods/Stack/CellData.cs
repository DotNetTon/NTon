using System.Text.Json.Serialization;

namespace NTon.TonClient.TonCenter.V2;

public readonly struct CellData
{
    [JsonPropertyName("b64")]
    public ByteArray Bytes { get; init; }

    [JsonPropertyName("len")]
    public int Length { get; init; }
}