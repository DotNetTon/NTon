using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using NTon.Adnl.DHT.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.TL;

[TLSchema("adnl.node id:PublicKey addr_list:adnl.addressList = adnl.Node")]
public record AdnlNode : TLSchema<AdnlNode>, IDeserializableTLSchema, IAdnlNode
{
    [JsonPropertyName("id")]
    public required IPublicKey Id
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

    /// <inheritdoc/>
    public AdnlNode() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public AdnlNode(ref TLReader reader)
    {
        Id = reader.ReadSchema<IPublicKey>();
        AddressList = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(true) + AddressList.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, true);
        writer.WriteSchema(AddressList, false);
    }
    public DhtNode ToDhtNode(int version)
    {
        return new()
        {
            Id = Id,
            AddressList = AddressList,
            Version = version
        };
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AdnlNode(ref reader);
}