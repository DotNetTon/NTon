using System.Net;
using NTon.Adnl.TL;
using NTon.Base.TL.Keys;

namespace NTon.Adnl.Tests;

public class IpAddressTest
{
    private static readonly PubED25519 PublicKey = new();

    [Fact]
    public void OverflowInt()
    {
        long value = 3156767037;
        long _value = -1138200259;
        IPAddress ipAddress = IPAddress.Parse("188.40.113.61");

        Assert.Equal(ipAddress, new UdpAddress(value, 0).IpAddress);
        Assert.Equal(_value, new UdpAddress(ipAddress, 0).Ip);

        Assert.Equal(ipAddress, new QuicAddress(value, 0).IpAddress);
        Assert.Equal(_value, new QuicAddress(ipAddress, 0).Ip);

        Assert.Equal(ipAddress, new LiteServerAddress(PublicKey, value, 0).IpAddress);
        Assert.Equal(_value, new LiteServerAddress(PublicKey, ipAddress, 0).Ip);
    }

    [Fact]
    public void NegativeInt()
    {
        long value = -1402455171;
        IPAddress ipAddress = IPAddress.Parse("172.104.59.125");

        Assert.Equal(ipAddress, new UdpAddress(value, 0).IpAddress);
        Assert.Equal(value, new UdpAddress(ipAddress, 0).Ip);

        Assert.Equal(ipAddress, new QuicAddress(value, 0).IpAddress);
        Assert.Equal(value, new QuicAddress(ipAddress, 0).Ip);

        Assert.Equal(ipAddress, new LiteServerAddress(PublicKey, value, 0).IpAddress);
        Assert.Equal(value, new LiteServerAddress(PublicKey, ipAddress, 0).Ip);
    }

    [Fact]
    public void PositiveInt()
    {
        long value = 89013260;
        IPAddress ipAddress = IPAddress.Parse("5.78.60.12");

        Assert.Equal(ipAddress, new UdpAddress(value, 0).IpAddress);
        Assert.Equal(value, new UdpAddress(ipAddress, 0).Ip);

        Assert.Equal(ipAddress, new QuicAddress(value, 0).IpAddress);
        Assert.Equal(value, new QuicAddress(ipAddress, 0).Ip);

        Assert.Equal(ipAddress, new LiteServerAddress(PublicKey, value, 0).IpAddress);
        Assert.Equal(value, new LiteServerAddress(PublicKey, ipAddress, 0).Ip);
    }
}