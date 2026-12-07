using System.Text;
using System.Text.Json.Serialization;
using NTon.TL;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Represents a DHT value's key.
/// </summary>
[TLSchema("dht.key id:int256 name:bytes idx:int = dht.Key")]
public record DhtKey : TLSchema<DhtKey>, IDeserializableTLSchema
{
    /// <summary>
    /// The maximum size of <see cref="Name"/>.
    /// </summary>
    public const int MaxNameLength = 127;

    /// <summary>
    /// The maximum value of <see cref="Index"/>.
    /// </summary>
    public const int MaxIndex = 15;

    /// <summary>
    /// The <see cref="Name">name</see> of an address DHT value key.
    /// </summary>
    public const string NameAddress = "address";

    /// <summary>
    /// The <see cref="Name">name</see> of overlay nodes DHT value key.
    /// </summary>
    public const string NameNodes = "nodes";

    /// <summary>
    /// The ID of a key.
    /// </summary>
    [JsonPropertyName("id")]
    public Hash Id { get; init; } = Hash.Zero;

    /// <summary>
    /// The type of key.
    /// </summary>
    [JsonPropertyName("name")]
    public string Name
    {
        get;
        init
        {
            if (value.Length is 0 or > MaxNameLength)
                throw new ArgumentOutOfRangeException(nameof(Name), $"Must be between 1 and {MaxNameLength}");

            field = value;
        }
    } = string.Empty;

    /// <summary>
    /// The index of a key.
    /// </summary>
    [JsonPropertyName("idx")]
    public int Index
    {
        get;
        init
        {
            if (value is < 0 or > MaxIndex)
                throw new ArgumentOutOfRangeException(nameof(Index), $"Must be between 0 and {MaxIndex}");

            field = value;
        }
    }

    /// <inheritdoc/>
    public DhtKey() { }

    /// <inheritdoc/>
    public DhtKey(ref TLReader reader)
    {
        Id = new(ref reader);
        Name = reader.ReadString(Encoding.ASCII);
        Index = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false) + TLArray.GetSize(Name.Length) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
        writer.Write(Name, Encoding.ASCII);
        writer.Write(Index);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtKey(ref reader);
}