using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A blockchain block data.
/// </summary>
internal readonly struct LiteServerBlockData
{
    [JsonPropertyName("id")]
    public TonApiBlockIdExt Id { get; init; }

    /// <inheritdoc cref="BoC"/>
    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("data")]
    public BoC Data { get; init; }
}