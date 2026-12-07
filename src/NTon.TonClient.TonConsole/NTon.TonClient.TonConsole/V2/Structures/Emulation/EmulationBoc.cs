using System.Text.Json.Serialization;
using NTon.Base.TLB.Currency;
using NTon.Base.TLB.Messages;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Bag-of-cells and additional parameters to configure emulation.
/// </summary>
/// <remarks>Schema name: #/components/schemas/EmulationBoc</remarks>
public readonly record struct EmulationBoc
{
    /// <inheritdoc cref="TLB.Cells.Bag.BoC"/>
    [JsonPropertyName("boc")]
    public BoC BoC { get; init; }

    /// <summary>
    /// The message to send.
    /// <para>When this parameter is specified, the message will be serialized to <see cref="TLB.Cells.Bag.BoC"/> and set to the parameter <see cref="BoC"/>.</para>
    /// </summary>
    [JsonIgnore]
    public IMessage? Message
    {
        get;
        init
        {
            field = value;

            if (value is not null)
                BoC = value.ToCell().ToBoC();
        }
    }

    /// <summary>
    /// Additional per account configuration.
    /// </summary>
    [JsonPropertyName("params")]
    public IReadOnlyList<AddressBalance>? Params { get; init; }
    public readonly record struct AddressBalance
    {
        [JsonPropertyName("address")]
        public Address Address { get; init; }

        [JsonPropertyName("balance")]
        public Grams Balance { get; init; }
    }
}