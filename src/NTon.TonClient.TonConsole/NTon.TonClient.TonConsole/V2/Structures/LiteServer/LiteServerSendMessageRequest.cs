using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// The JSON wrapper for BoC.
/// </summary>
/// <remarks>Schema name: #/components/requestBodies/LiteServerSendMessageRequest</remarks>
internal readonly struct LiteServerSendMessageRequest
{
    [JsonPropertyName("body")]
    public BoC Body { get; init; }
}