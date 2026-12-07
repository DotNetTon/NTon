using System.Net;
using System.Text.Json.Serialization;

namespace NTon.Adnl.TL;

/// <summary>
/// Represents an ADNL endpoint that contains an IPv6 address and port number to connect via the ADNL UDP protocol.
/// </summary>
[TLSchema("adnl.address.udp6 ip:int128 port:int = adnl.Address")]
public record Udp6Address : TLSchema<Udp6Address>, IAdnlAddress, IAdnlEndPoint
{
    /// <summary>
    /// The IPv6 address of the ADNL endpoint, represented as a number.
    /// </summary>
    [JsonPropertyName("ip")]
    public Int128 Ip { get; }

    [JsonPropertyName("port")]
    public int Port { get; }

    [JsonIgnore]
    public IPAddress IpAddress { get; }

    [JsonIgnore]
    public IPEndPoint IpEndPoint => field ??= new(IpAddress, Port);

    /// <summary>
    /// Initializes a new instance of a TL schema with specified parameters.
    /// </summary>
    /// <param name="ip">The IPv6 address of an ADNL endpoint.</param>
    /// <param name="port"><inheritdoc cref="IAdnlEndPoint.Port" path="/summary"/></param>
    [JsonConstructor]
    public Udp6Address(Int128 ip, int port)
    {
        IpAddress = ip.ToIpAddress();
        Ip = ip;
        Port = port;
    }

    /// <inheritdoc cref="Udp6Address(Int128, int)"/>
    /// <inheritdoc cref="IpAddressHelper.ToInt128(IPAddress)" path="/exception"/>
    public Udp6Address(IPAddress ip, int port)
    {
        Ip = ip.ToInt128();
        Port = port;
        IpAddress = ip;
    }

    /// <inheritdoc cref="Udp6Address(Int128, int)"/>
    /// <param name="ipEndPoint"><inheritdoc cref="IAdnlEndPoint.IpEndPoint" path="/summary"/></param>
    public Udp6Address(IPEndPoint ipEndPoint)
        : this(ipEndPoint.Address, ipEndPoint.Port) => IpEndPoint = ipEndPoint;

    /// <inheritdoc/>
    public Udp6Address(ref TLReader reader) : this(reader.ReadInt128(), reader.ReadInt32()) { }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 20;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Ip);
        writer.Write(Port);
    }
    public virtual bool Equals(Udp6Address? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return Ip == other.Ip && Port == other.Port;
    }
    public override int GetHashCode() => HashCode.Combine(Ip, Port);
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new Udp6Address(ref reader);
}