using MissingValues;
using System.Text.Json.Serialization;
using NTon.Json;
using NTon.TLB.Cells.Bag;
using NTon.Utils;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/TvmStackRecord</remarks>
public readonly record struct TvmStackRecord
{
    [BytesJsonConverter<BoC>(BytesEncoding.Hex)]
    [JsonPropertyName("cell")]
    public BoC? Cell { get; init; }

    [JsonConverter(typeof(HexNumberJsonConverter<Int256>))]
    [JsonPropertyName("num")]
    public Int256? Num { get; init; }

    [JsonPropertyName("tuple")]
    public IReadOnlyList<TvmStackRecord>? Tuple { get; init; }

    [JsonPropertyName("type")]
    public TvmStackRecordType Type { get; init; }
}