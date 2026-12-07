using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Represents DHT node information.
/// </summary>
[TLSchema("dht.node id:PublicKey addr_list:adnl.addressList version:int signature:bytes = dht.Node")]
public record DhtNode : SignableTLSchema<DhtNode>, IDeserializableTLSchema, IAdnlNode
{
    /// <summary>
    /// Represents an object that contains a DHT node and their distance (XOR between keys hash) to a specified DHT key.
    /// </summary>
    /// <param name="DhtNode">The DHT node information.</param>
    /// <param name="DistanceToTargetKey">The distance to a specified DHT key.</param>
    public record Distance(DhtNode DhtNode, Hash DistanceToTargetKey) : IComparable<Distance>
    {
        public int CompareTo(Distance? other)
        {
            if (ReferenceEquals(this, other))
                return 0;

            return other is null ? 1 : DistanceToTargetKey.CompareTo(other.DistanceToTargetKey);
        }
    }

    [JsonPropertyName("id")]
    public override required IPublicKey Id
    {
        get;
        init
        {
            field = value;
            IdShort = new() { Id = value.GetHash() };
        }
    } = null!;

    [JsonIgnore]
    public IdShort IdShort { get; private init; } = null!;

    [JsonPropertyName("addr_list")]
    public required AddressList AddressList { get; init; }

    /// <summary>
    /// The version of DHT node information.
    /// </summary>
    /// <remarks>
    /// It's a UNIX timestamp.
    /// </remarks>
    [JsonPropertyName("version")]
    public int Version { get; init; }

    /// <inheritdoc/>
    public DhtNode() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DhtNode(ref TLReader reader)
    {
        Id = reader.ReadSchema<IPublicKey>();
        AddressList = new(ref reader);
        Version = reader.ReadInt32();
        Signature = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Id.GetPayloadSize(true) +
            AddressList.GetPayloadSize(false) +
            Signature.GetPayloadSize(false) +
            4;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, true);
        writer.WriteSchema(AddressList, false);
        writer.Write(Version);
        writer.WriteSchema(Signature, false);
    }
    public DhtNode AsStaticNode()
    {
        return this with
        {
            Id = Id,
            AddressList = new() { Addresses = AddressList.Addresses },
            Version = -1
        };
    }
    public AdnlNode ToAdnlNode()
    {
        IAdnlAddress[] addresses = new IAdnlAddress[AddressList.Addresses.Count];

        for (int i = 0; i < addresses.Length; i++)
            addresses[i] = AddressList.Addresses[i];

        return new()
        {
            Id = Id,
            AddressList = new AddressList
            {
                Addresses = addresses.AsReadOnly(),
                Version = AddressList.Version,
                ReinitDate = AddressList.ReinitDate,
                Priority = AddressList.Priority,
                ExpireAt = AddressList.ExpireAt
            }
        };
    }

    /// <summary>
    /// Calculates a distance between this DHT node and specified DHT key,
    /// and creates an object <see cref="Distance"/> that contains its result.
    /// </summary>
    /// <param name="targetKey">The hash of the DHT key.</param>
    /// <returns>The object <see cref="Distance"/>.</returns>
    public Distance WithDistance(Hash targetKey) => new(this, IdShort.Id ^ targetKey);
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtNode(ref reader);
}