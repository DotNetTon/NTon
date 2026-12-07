using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A token chart.
/// </summary>
/// <remarks>Schema name: #/components/schemas/ChartPoints</remarks>
internal readonly struct ChartPoints
{
    [JsonPropertyName("points")]
    public JsonArray Points
    {
        get;
        init
        {
            ChartPoint[] list = new ChartPoint[value.Count];

            for (int i = 0; i < value.Count; i++)
            {
                if (value[i] is not JsonArray pointArray || pointArray.Count < 2)
                    throw new JsonException("Invalid point format.");

                list[i] = new ChartPoint
                {
                    Time = pointArray[0]!.GetValue<uint>(),
                    Price = pointArray[1]!.GetValue<decimal>()
                };
            }

            field = value;
            List = list.AsReadOnly();
        }
    }

    [JsonIgnore]
    public IReadOnlyList<ChartPoint> List { get; private init; }
}