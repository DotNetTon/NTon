using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;

namespace NTon.Adnl.TL;

/// <summary>
/// Represents an address list that listens to an ADNL node.
/// </summary>
[TLSchema("adnl.addressList " +
    "addrs:(vector adnl.Address) " +
    "version:int " +
    "reinit_date:int " +
    "priority:int " +
    "expire_at:int " +
    "= adnl.AddressList"
)]
public record AddressList : TLSchema<AddressList>, IDeserializableTLSchema
{
    [JsonPropertyName("addrs")]
    public required IReadOnlyList<IAdnlAddress> Addresses { get; init; }

    [JsonPropertyName("version")]
    public int Version { get; init; }

    [JsonPropertyName("reinit_date")]
    public int ReinitDate { get; init; }

    [JsonPropertyName("priority")]
    public int Priority { get; init; }

    [JsonPropertyName("expire_at")]
    public int ExpireAt { get; init; }

    /// <inheritdoc/>
    public AddressList() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public AddressList(ref TLReader reader)
    {
        Addresses = reader.ReadSchemas<IAdnlAddress>().AsReadOnly();
        Version = reader.ReadInt32();
        ReinitDate = reader.ReadInt32();
        Priority = reader.ReadInt32();
        ExpireAt = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + ITLSchema.GetPayloadSize(Addresses, true) + 16;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchemas(Addresses, true);
        writer.Write(Version);
        writer.Write(ReinitDate);
        writer.Write(Priority);
        writer.Write(ExpireAt);
    }
    public virtual bool Equals(AddressList? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return
            Version == other.Version &&
            ReinitDate == other.ReinitDate &&
            Priority == other.Priority &&
            ExpireAt == other.ExpireAt &&
            Addresses.SequenceEqual(other.Addresses);
    }
    public override int GetHashCode() => HashCode.Combine(Version, ReinitDate, Priority, ExpireAt, Addresses);
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AddressList(ref reader);
}