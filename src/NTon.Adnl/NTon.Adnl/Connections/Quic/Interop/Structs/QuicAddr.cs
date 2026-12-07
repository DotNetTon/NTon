using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace NTon.Adnl.Connections.Quic.Interop;

[StructLayout(LayoutKind.Explicit)]
public struct QuicAddr
{
    [FieldOffset(0)]
    public QuicAddrIn Ipv4;

    [FieldOffset(0)]
    public QuicAddrIn6 Ipv6;

    [FieldOffset(0)]
    public QuicAddrFamilyAndLen FamilyLen;
    public int Family
    {
        get => HasLength ? FamilyLen.sin_family_bsd : FamilyLen.sin_family;
        set
        {
            if (HasLength)
                FamilyLen.sin_family_bsd = (byte)value;
            else
                FamilyLen.sin_family = (ushort)value;
        }
    }
    public IPEndPoint ToIpEndPoint()
    {
        Span<byte> quicAddrBytes = MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref this, 1));
        SocketAddress socketAddress = Family switch
        {
            2 => new(AddressFamily.InterNetwork, 16),  // IPv4
            23 or 10 or 30 => new(AddressFamily.InterNetworkV6, 28), // IPv6
            _ => throw new NotSupportedException($"Unsupported address family: {Family}")
        };

        quicAddrBytes[..socketAddress.Size].CopyTo(socketAddress.Buffer.Span);

        return (IPEndPoint)Factory.Create(socketAddress);
    }
    private static bool HasLength =>
        OperatingSystem.IsFreeBSD() ||
        OperatingSystem.IsIOS() ||
        OperatingSystem.IsMacOS() ||
        OperatingSystem.IsMacCatalyst() ||
        OperatingSystem.IsTvOS();
    private static readonly IPEndPoint Factory = new(IPAddress.Loopback, 0);
    public static QuicAddr FromIpEndPoint(IPEndPoint remoteEndPoint)
    {
        QuicAddr quicAddr = new();
        Span<byte> quicAddrBytes = MemoryMarshal.AsBytes(MemoryMarshal.CreateSpan(ref quicAddr, 1));
        remoteEndPoint.Serialize().Buffer.Span.CopyTo(quicAddrBytes);

        return quicAddr;
    }
}

[StructLayout(LayoutKind.Explicit)]
public struct QuicAddrFamilyAndLen
{
    [FieldOffset(0)]
    public ushort sin_family;

    [FieldOffset(0)]
    public byte sin_len;

    [FieldOffset(1)]
    public byte sin_family_bsd;
}

[StructLayout(LayoutKind.Sequential)]
public struct QuicAddrIn
{
    public QuicAddrFamilyAndLen sin_family;
    public ushort sin_port;
    public InlineArray4<byte> sin_addr;
}

[StructLayout(LayoutKind.Sequential)]
public struct QuicAddrIn6
{
    public QuicAddrFamilyAndLen sin6_family;
    public ushort sin6_port;
    public uint sin6_flowinfo;
    public InlineArray16<byte> sin6_addr;
    public uint sin6_scope_id;
}