using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;

namespace NTon.Adnl;

public static class IpAddressHelper
{
    /// <summary>
    /// Converts an IPv4 address in integer representation to <see cref="IPAddress"/>.
    /// </summary>
    /// <param name="address">The IPv4 address in an integer representation.</param>
    /// <returns>The IPv4 address.</returns>
    /// <inheritdoc cref="IPAddress(long)" path="/exception"/>
    public static IPAddress ToIpAddress(this long address)
        => new((uint)IPAddress.HostToNetworkOrder((int)address));

    /// <summary>
    /// Converts an IPv6 address in integer representation to <see cref="IPAddress"/>.
    /// </summary>
    /// <param name="address">The IPv6 address in an integer representation.</param>
    /// <returns>The IPv6 address.</returns>
    /// <inheritdoc cref="IPAddress(ReadOnlySpan{byte})" path="/exception"/>
    /// <inheritdoc cref="BinaryPrimitives.WriteInt128BigEndian(Span{byte}, Int128)" path="/exception"/>
    public static IPAddress ToIpAddress(this Int128 address)
    {
        Span<byte> bytes = stackalloc byte[16];
        BinaryPrimitives.WriteInt128BigEndian(bytes, address);

        return new IPAddress(bytes);
    }

    /// <summary>
    /// Converts <see cref="IPAddress">IPv4 address</see> to integer representation.
    /// </summary>
    /// <param name="address">The IPv4 address.</param>
    /// <returns>The integer representation of the IPv4 address.</returns>
    /// <exception cref="Exception"/>
    /// <exception cref="ArgumentException"/>
    /// <inheritdoc cref="BinaryPrimitives.ReadUInt32BigEndian(ReadOnlySpan{byte})" path="/exception"/>
    public static long ToInt64(this IPAddress address)
    {
        if (address.AddressFamily != AddressFamily.InterNetwork)
            throw new ArgumentException("Must be IPv4 address.", nameof(address));

        Span<byte> buffer = stackalloc byte[4];

        if (!address.TryWriteBytes(buffer, out _))
            throw new Exception("Failed to convert IP address.");

        uint value = BinaryPrimitives.ReadUInt32BigEndian(buffer);

        if (value > int.MaxValue)
            return unchecked((int)value);

        return value;
    }

    /// <summary>
    /// Converts <see cref="IPAddress">IPv6 address</see> to integer representation.
    /// </summary>
    /// <param name="address">The IPv6 address.</param>
    /// <returns>The integer representation of the IPv6 address.</returns>
    /// <exception cref="Exception"/>
    /// <exception cref="ArgumentException"/>
    /// <inheritdoc cref="BinaryPrimitives.ReadInt128BigEndian(ReadOnlySpan{byte})" path="/exception"/>
    public static Int128 ToInt128(this IPAddress address)
    {
        if (address.AddressFamily != AddressFamily.InterNetworkV6)
            throw new ArgumentException("Must be IPv6 address.", nameof(address));

        Span<byte> buffer = stackalloc byte[16];

        return !address.TryWriteBytes(buffer, out _)
            ? throw new Exception("Failed to convert IP address.")
            : BinaryPrimitives.ReadInt128BigEndian(buffer);
    }
}