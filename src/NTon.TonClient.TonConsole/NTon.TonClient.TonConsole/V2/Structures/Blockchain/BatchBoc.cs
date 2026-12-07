using System.Text.Json.Serialization;
using NTon.Base.TLB.Messages;
using NTon.TLB.Cells.Bag;

namespace NTon.TonClient.TonConsole.V2;

/// <summary>
/// Both a single BoC and a batch of BoC.
/// </summary>
/// <remarks>Schema name: #/components/requestBodies/BatchBoc</remarks>
public readonly record struct BatchBoc
{
    /// <summary>
    /// No more than 5 items.
    /// </summary>
    [JsonPropertyName("batch")]
    public ICollection<BoC>? Batch
    {
        get;
        init
        {
            if (value?.Count > 5)
                throw new ArgumentException("No more than 5 items.", nameof(Batch));

            field = value;
        }
    }

    /// <summary>
    /// The messages to send.
    /// <para>When this parameter is specified, the messages will be serialized to <see cref="TLB.Cells.Bag.BoC"/> and set to the parameter <see cref="Batch"/>.</para>
    /// </summary>
    [JsonIgnore]
    public ICollection<Message>? BatchMessages
    {
        get;
        init
        {
            field = value;

            if (value is not null)
            {
                if (value.Count > 5)
                    throw new ArgumentException("No more than 5 items.", nameof(BatchMessages));

                Batch = [.. value.Select(message => message.ToCell().ToBoC())];
            }
        }
    }

    [JsonPropertyName("boc")]
    public BoC? BoC { get; init; }

    /// <summary>
    /// The message to send.
    /// <para>When this parameter is specified, the message will be serialized to <see cref="TLB.Cells.Bag.BoC"/> and set to the parameter <see cref="BoC"/>.</para>
    /// </summary>
    [JsonIgnore]
    public Message? Message
    {
        get;
        init
        {
            field = value;

            if (value is not null)
                BoC = value.ToCell().ToBoC();
        }
    }

    [JsonPropertyName("meta")]
    public IReadOnlyDictionary<string, object>? Meta { get; init; }
}