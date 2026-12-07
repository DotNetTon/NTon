using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The JSON wrapper for BoC.
/// </summary>
/// <remarks>Schema name: #/components/requestBodies/Boc</remarks>
internal readonly struct BoCBodyRequest
{
    [JsonPropertyName("boc")]
    public BoC BoC { get; init; }
}