using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonConsole.V2;

/// <remarks>Schema name: #/components/schemas/SignRawParams</remarks>
public readonly record struct SignRawMessage
{
    [JsonPropertyName("address")]
    public Address Address { get; init; }

    /// <summary>
    /// Number of nanocoins to send.
    /// </summary>
    [JsonPropertyName("amount")]
    public Coins Amount { get; init; }

    /// <summary>
    /// The <see cref="BoC">BoC</see> with message.
    /// </summary>
    [JsonPropertyName("payload")]
    public ByteArray Payload { get; init; }

    /// <summary>
    /// The <see cref="BoC">BoC</see> with <see cref="Base.TLB.Messages.StateInit"/>.
    /// </summary>
    [JsonPropertyName("stateInit")]
    public ByteArray StateInit { get; init; }
}