using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.TL;

/// <summary>
/// Exposes ADNL node information.
/// </summary>
public interface IAdnlNode : ITLSchema
{
    /// <summary>
    /// The ADNL public key of a node.
    /// </summary>
    [JsonPropertyName("id")]
    IPublicKey Id { get; }

    /// <summary>
    /// The ADNL public key hash of a node.
    /// </summary>
    [JsonIgnore]
    IdShort IdShort { get; }

    /// <summary>
    /// The address list that listens to an ADNL node.
    /// </summary>
    [JsonPropertyName("addr_list")]
    AddressList AddressList { get; }
}