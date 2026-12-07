using System.Net;
using System.Text.Json.Serialization;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.TL;

/// <summary>
/// Represents an LiteServer endpoint that contains an IPv4 address, port number and ADNL public key to connect via the TCP protocol.
/// </summary>
public record LiteServerAddress : IAdnlEndPoint
{
    /// <summary>
    /// The IPv4 address of the LiteServer endpoint, represented as a number.
    /// </summary>
    [JsonPropertyName("ip")]
    public long Ip { get; }

    [JsonPropertyName("port")]
    public int Port { get; }

    /// <summary>
    /// The ADNL public key of a LiteServer.
    /// </summary>
    [JsonPropertyName("id")]
    public IPublicKey Id { get; }

    [JsonIgnore]
    public IPAddress IpAddress { get; }

    [JsonIgnore]
    public IPEndPoint IpEndPoint => field ??= new(IpAddress, Port);

    /// <summary>
    /// Initializes a new instance of a TL schema with specified parameters.
    /// </summary>
    /// <param name="id"><inheritdoc cref="Id" path="/summary"/></param>
    /// <param name="ip">The IPv4 address of an ADNL endpoint.</param>
    /// <param name="port"><inheritdoc cref="IAdnlEndPoint.Port" path="/summary"/></param>
    [JsonConstructor]
    public LiteServerAddress(IPublicKey id, long ip, int port)
    {
        IpAddress = ip.ToIpAddress();
        Id = id;
        Ip = ip;
        Port = port;
    }

    /// <inheritdoc cref="LiteServerAddress(IPublicKey, long, int)"/>
    /// <inheritdoc cref="IpAddressHelper.ToInt64(IPAddress)" path="/exception"/>
    public LiteServerAddress(IPublicKey id, IPAddress ip, int port)
    {
        Ip = ip.ToInt64();
        Id = id;
        Port = port;
        IpAddress = ip;
    }

    /// <inheritdoc cref="LiteServerAddress(IPublicKey, long, int)"/>
    /// <param name="ipEndPoint"><inheritdoc cref="IAdnlEndPoint.IpEndPoint" path="/summary"/></param>
    public LiteServerAddress(IPublicKey id, IPEndPoint ipEndPoint)
        : this(id, ipEndPoint.Address, ipEndPoint.Port) => IpEndPoint = ipEndPoint;

    /// <inheritdoc/>
    public LiteServerAddress(ref TLReader reader)
        : this(reader.ReadSchema<IPublicKey>(), reader.ReadInt32(), reader.ReadInt32()) { }
    public virtual bool Equals(LiteServerAddress? other)
    {
        if (other is null)
            return false;

        if (ReferenceEquals(this, other))
            return true;

        return Id == other.Id && Ip == other.Ip && Port == other.Port;
    }
    public override int GetHashCode() => HashCode.Combine(Id, Ip, Port);
}