using System.Text.Json.Serialization;

namespace NTon.TonClient.TonStream.V1;

/// <summary>
/// Exposes a structure that contains subscription parameters.
/// </summary>
public interface ISubscriptionParams
{
    /// <summary>
    /// The name of the JSON field that contains a subscription name.
    /// </summary>
    public const string SubscriptionJsonFieldName = "subscription";

    /// <summary>
    /// The subscription name.
    /// </summary>
    [JsonPropertyName(SubscriptionJsonFieldName)]
    public string Subscription { get; } 
}