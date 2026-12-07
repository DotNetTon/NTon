using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonCenter.V2;

/// <summary>
/// The JSON wrapper for BoC.
/// </summary>
internal readonly struct SendBoCRequest
{
    [JsonPropertyName("boc")]
    public required BoC BoC { get; init; }
}