using System.Text.Json.Serialization;

namespace NTon.TonClient.TonStream.V1;

/// <summary>
/// Represents a structure that contains block data subscription parameters.
/// </summary>
public readonly struct BlockSubscriptionParams : ISubscriptionParams
{
    /// <inheritdoc/>
    /// <remarks>
    /// By default, it always <see cref="SubscriptionName.Block"/>.
    /// </remarks>
    [JsonPropertyName(ISubscriptionParams.SubscriptionJsonFieldName)]
    public string Subscription => SubscriptionName.Block;

    /// <summary>
    /// The list of workchains.
    /// </summary>
    [JsonPropertyName("workchains")]
    public IReadOnlyCollection<Workchain>? Workchains { get; init; }

    /// <summary>
    /// Indicates that a header of a block will be included in notifications.
    /// </summary>
    [JsonPropertyName("include_block_header")]
    public bool IncludeBlockHeader
    {
        get;
        init
        {
            if (value)
                Flags |= BlockNotificationFlags.IncludeBlockHeader;

            field = value;
        }
    }

    /// <summary>
    /// Indicates that transactions of a block will be included in notifications.
    /// </summary>
    [JsonPropertyName("include_transactions")]
    public bool IncludeTransactions
    {
        get;
        init
        {
            if (value)
                Flags |= BlockNotificationFlags.IncludeTransactions;

            field = value;
        }
    }

    /// <summary>
    /// Indicates that modified account states of a block will be included in notifications.
    /// </summary>
    [JsonPropertyName("include_account_states")]
    public bool IncludeAccountStates
    {
        get;
        init
        {
            if (value)
                Flags |= BlockNotificationFlags.IncludeAccountStates;

            field = value;
        }
    }

    /// <summary>
    /// The include_* flags as the enum value.
    /// </summary>
    [JsonIgnore]
    public BlockNotificationFlags Flags { get; private init; }
}