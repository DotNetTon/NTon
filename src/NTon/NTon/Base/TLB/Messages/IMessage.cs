using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Exposes a TON blockchain message.
/// </summary>
/// <remarks>
/// A message is a packet of data sent between actors (users, applications, smart contracts).
/// It typically contains information instructing the receiver on what action to perform,
/// such as updating storage or sending a new message.
/// </remarks>
/// <seealso href="https://docs.ton.org/develop/smart-contracts/guidelines/message-delivery-guarantees#what-is-a-message"/>
[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(Message), "message")]
[JsonDerivedType(typeof(MessageRelaxed), "message_relaxed")]
public interface IMessage : ITLBSchema
{
    /// <summary>
    /// Detailed message properties define destination and its value.
    /// </summary>
    [JsonPropertyName("info")]
    IMessageInfo Info { get; }

    /// <summary>
    /// General structure using in TON for initilizing new contracts.
    /// </summary>
    [JsonPropertyName("init")]
    StateInit? Init { get; }

    /// <summary>
    /// Message payload.
    /// </summary>
    [JsonConverter(typeof(MessageAnyJsonConverter))]
    [JsonPropertyName("body")]
    ITLBSchema Body { get; }

    /// <summary>
    /// Return a value of the parameter 'CreatedTL' in a message <see cref="Info"/> or zero if the parameter doesn't exist.
    /// </summary>
    /// <returns>The value of the parameter 'CreatedTL' in a message <see cref="Info"/> or zero if the parameter doesn't exist.</returns>
    ulong GetCreatedLt();
}