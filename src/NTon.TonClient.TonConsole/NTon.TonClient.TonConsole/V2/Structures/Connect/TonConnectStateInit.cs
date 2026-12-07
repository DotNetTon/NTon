using System.Text.Json.Serialization;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// A state init for TON connect.
/// </summary>
internal readonly struct TonConnectStateInit
{
    /// <inheritdoc cref="BoC"/>
    [JsonPropertyName("state_init")]
    public BoC StateInit { get; init; }
}