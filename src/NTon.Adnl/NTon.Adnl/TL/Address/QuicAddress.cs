using System.Net;
using System.Text.Json.Serialization;

namespace NTon.Adnl.TL;

/// <summary>
/// Represents an ADNL endpoint that contains an IPv6 address and port number to connect via the QUIC protocol.
/// </summary>
[TLSchema("adnl.address.quic ip:int port:int = adnl.Address")]
public record QuicAddress : TLSchema<QuicAddress>, IAdnlAddress, IAdnlEndPoint
{
    /// <summary>
    /// The IPv4 address of the ADNL endpoint, represented as a number.
    /// </summary>
    [JsonPropertyName("ip")]
    public long Ip { get; }

    [JsonPropertyName("port")]
    public int Port { get; }

    [JsonIgnore]
    public IPAddress IpAddress { get; }

    [JsonIgnore]
    public IPEndPoint IpEndPoint => field ??= new(IpAddress, Port);

    /// <summary>
    /// Initializes a new instance of a TL schema with specified parameters.
    /// </summary>
    /// <param name="ip">The IPv4 address of an ADNL endpoint.</param>
    /// <param name="port"><inheritdoc cref="IAdnlEndPoint.Port" path="/summary"/></param>
    [JsonConstructor]
    public QuicAddress(long ip, int port)
    {
        IpAddress = ip.ToIpAddress();
        Ip = ip;
        Port = port;
    }

    /// <inheritdoc cref="QuicAddress(long, int)"/>
    /// <inheritdoc cref="IpAddressHelper.ToInt64(IPAddress)" path="/exception"/>
    public QuicAddress(IPAddress ip, int port)
    {
        Ip = ip.ToInt64();
        Port = port;
        IpAddress = ip;
    }

    /// <inheritdoc cref="QuicAddress(long, int)"/>
    /// <param name="ipEndPoint"><inheritdoc cref="IAdnlEndPoint.IpEndPoint" path="/summary"/></param>
    public QuicAddress(IPEndPoint ipEndPoint)
        : this(ipEndPoint.Address, ipEndPoint.Port) => IpEndPoint = ipEndPoint;

    /// <inheritdoc/>
    public QuicAddress(ref TLReader reader) : this(reader.ReadInt32(), reader.ReadInt32()) { }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((int)Ip);
        writer.Write(Port);
    }
    public virtual bool Equals(QuicAddress? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return Ip == other.Ip && Port == other.Port;
    }
    public override int GetHashCode() => HashCode.Combine(Ip, Port);
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new QuicAddress(ref reader);
}