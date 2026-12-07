using System.Runtime.InteropServices;
using System.Text;

namespace NTon.Adnl.Connections.Quic.Interop;

/// <summary>
/// All available information for a new incoming QUIC connection.
/// </summary>
/// <seealso href="https://microsoft.github.io/msquic/msquicdocs/docs/api/QUIC_NEW_CONNECTION_INFO.html"/>
[StructLayout(LayoutKind.Sequential)]
public readonly unsafe ref struct QuicNewConnectionInfo
{
    /// <summary>
    /// The QUIC version negotiated for the new incoming connection.
    /// </summary>
    public readonly uint QuicVersion;

    /// <summary>
    /// This field indicates the local address of the new incoming connection.
    /// </summary>
    public readonly QuicAddr* LocalAddress;

    /// <summary>
    /// This field indicates the remote address of the new incoming connection.
    /// </summary>
    public readonly QuicAddr* RemoteAddress;

    /// <summary>
    /// This field indicates the length of the crypto buffer.
    /// </summary>
    public readonly uint CryptoBufferLength;

    /// <summary>
    /// This field indicates the total bytes of the client ALPN list.
    /// </summary>
    public readonly ushort ClientAlpnListLength;

    /// <summary>
    /// This field indicates the length of the server name (SNI).
    /// </summary>
    public readonly ushort ServerNameLength;

    /// <summary>
    /// This field indicates the length of the negotiated ALPN.
    /// </summary>
    public readonly byte NegotiatedAlpnLength;

    /// <summary>
    /// This pointer indicates the crypto buffer for the new incoming connection.
    /// </summary>
    public readonly byte* CryptoBuffer;

    /// <summary>
    /// This pointer indicates the sent ALPN list from the client via the new incoming connection.
    /// </summary>
    public readonly byte* ClientAlpnList;

    /// <summary>
    /// This pointer indicates the negotiated ALPN between server and client.
    /// </summary>
    public readonly byte* NegotiatedAlpn;

    /// <summary>
    /// This pointer indicates the server name (SNI) of the new incoming connection.
    /// </summary>
    public readonly sbyte* ServerName;
    public Span<byte> GetCryptoBufferSpan()
    {
        if (CryptoBuffer is null || CryptoBufferLength == 0)
            return Span<byte>.Empty;

        return new Span<byte>(CryptoBuffer, (int)CryptoBufferLength);
    }
    public List<string> GetClientAlpnList()
    {
        List<string> result = [];

        if (ClientAlpnList is null || ClientAlpnListLength == 0)
            return result;

        byte* buffer = ClientAlpnList;
        ushort length = ClientAlpnListLength;
        int position = 0;

        while (position < length)
        {
            byte alpnLength = buffer[position];
            position++;

            if (position + alpnLength > length)
                break;

            string alpn = Encoding.UTF8.GetString(buffer + position, alpnLength);

            result.Add(alpn);
            position += alpnLength;
        }

        return result;
    }
    public string GetNegotiatedAlpn()
    {
        if (NegotiatedAlpn is null || NegotiatedAlpnLength == 0)
            return string.Empty;

        return Encoding.UTF8.GetString(NegotiatedAlpn, NegotiatedAlpnLength);
    }
    public string GetServerName()
    {
        if (ServerName is null || ServerNameLength == 0)
            return string.Empty;

        return Encoding.UTF8.GetString(NegotiatedAlpn, NegotiatedAlpnLength);
    }
}