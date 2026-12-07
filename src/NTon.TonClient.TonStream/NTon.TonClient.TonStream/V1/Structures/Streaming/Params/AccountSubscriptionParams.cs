using System.Text.Json.Serialization;

namespace NTon.TonClient.TonStream.V1;

/// <summary>
/// Represents a structure that contains account data subscription parameters.
/// </summary>
public readonly struct AccountSubscriptionParams : ISubscriptionParams
{
    /// <inheritdoc/>
    /// <remarks>
    /// By default, it always <see cref="SubscriptionName.Account"/>.
    /// </remarks>
    [JsonPropertyName(ISubscriptionParams.SubscriptionJsonFieldName)]
    public string Subscription => SubscriptionName.Account;

    /// <summary>
    /// The list of addresses.
    /// </summary>
    [JsonPropertyName("addresses")]
    public IReadOnlyCollection<IAddress?>? Addresses { get; init; }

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
                Flags |= AccountNotificationFlags.IncludeTransactions;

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
                Flags |= AccountNotificationFlags.IncludeAccountStates;

            field = value;
        }
    }

    /// <summary>
    /// The include_* flags as the enum value.
    /// </summary>
    [JsonIgnore]
    public AccountNotificationFlags Flags { get; private init; }
}