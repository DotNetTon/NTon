using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using NTon.Utils;

namespace NTon.Adnl.Connections;

/// <summary>
/// Represents an instrument for resolving a public endpoint with STUN protocol.
/// </summary>
/// <param name="stunServers">The list of STUN servers.</param>
public class StunResolver(DnsEndPoint[] stunServers) : PublicIPResolver
{
    public const uint Magic = 0x2112A442;
    public static StunResolver Instance { get; }
    public TimeSpan ResponseTimeout { get; init; } = TimeSpan.FromMilliseconds(1500);

    private static readonly DnsEndPoint[] DefaultStunServers = [
        new("stun1.l.google.com", 19302),
        new("stun2.l.google.com", 19302),
        new("stun3.l.google.com", 19302),
        new("stun4.l.google.com", 19302),
        new("stun.cloudflare.com", 3478),
    ];
    static StunResolver() => Instance = new();
    public StunResolver() : this(DefaultStunServers) { }
    public override async Task<IPEndPoint> ResolveAsync(Socket socket, CancellationToken cancellationToken = default)
    {
        if (socket.ProtocolType != ProtocolType.Udp)
            throw new ArgumentException("The socket should be of the UDP protocol.", nameof(socket));

        if (IsLocalhost(socket, out IPEndPoint ipEndPoint))
            return ipEndPoint;

        byte[] buffer = new byte[StunQuery.ResponseSize];

        for (int i = 0, count = stunServers.Length; i < count; i++)
        {
            using CancellationTokenSource cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(ResponseTimeout);

            try
            {
                StunQuery stunQuery = new(socket, stunServers[i]);

                return await stunQuery.Execute(buffer, cts.Token).ConfigureAwait(false);
            }
            catch { /* ignore */ }
        }

        throw new IOException("STUN servers are unreachable.");
    }
    public override async Task<IPEndPoint> ResolveAsync(IPEndPoint ipEndPoint, CancellationToken cancellationToken = default)
    {
        if (IsLocalhost(ipEndPoint))
            return ipEndPoint;

        using Socket socket = new(ipEndPoint.AddressFamily, SocketType.Dgram, ProtocolType.Udp);
        socket.DontFragment = true;
        socket.Bind(ipEndPoint);

        return await ResolveAsync(socket, cancellationToken).ConfigureAwait(false);
    }
    private readonly struct StunQuery(Socket socket, DnsEndPoint stunServer)
    {
        public const int RequestSize = 20;
        public const int ResponseSize = 64;

        private readonly ulong _queryId = QueryIdGenerator.GetUInt64();
        public async ValueTask<IPEndPoint> Execute(byte[] buffer, CancellationToken cancellationToken)
        {
            IPEndPoint endPoint = await ResolveStunServer(cancellationToken).ConfigureAwait(false);
            SerializeRequest(buffer);

            await socket.SendToAsync(
                buffer.AsMemory(0, RequestSize),
                SocketFlags.None,
                endPoint,
                cancellationToken
            ).ConfigureAwait(false);

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    SocketReceiveFromResult result = await socket.ReceiveFromAsync(
                        buffer,
                        SocketFlags.None,
                        endPoint,
                        cancellationToken
                    );

                    return ParseStunResponse(buffer.AsSpan(0, result.ReceivedBytes));
                }
                catch { /* ignore */ }
            }
        }
        private async ValueTask<IPEndPoint> ResolveStunServer(CancellationToken cancellationToken)
        {
            IPAddress[] ipAddresses = await Dns.GetHostAddressesAsync(
                stunServer.Host,
                socket.AddressFamily,
                cancellationToken
            );

            IPAddress ipAddress = ipAddresses.Length switch
            {
                0 => throw new IOException(
                    $"Can't resolve STUN server '{stunServer.Host}' for address family '{socket.AddressFamily}'."
                ),
                1 => ipAddresses[0],
                _ => ipAddresses[Random.Shared.Next(0, ipAddresses.Length)]
            };

            return new (ipAddress, stunServer.Port);
        }
        private void SerializeRequest(byte[] buffer)
        {
            Span<byte> stunRequest = buffer.AsSpan(0, RequestSize);

            BinaryPrimitives.WriteUInt32BigEndian(stunRequest, 0x00010000); // type and payload length
            BinaryPrimitives.WriteUInt32BigEndian(stunRequest[4..], Magic); // magic bytes
            BinaryPrimitives.WriteUInt64BigEndian(stunRequest[8..16], _queryId); // query ID
        }
        private IPEndPoint ParseStunResponse(Span<byte> response)
        {
            if (response.Length < RequestSize)
                throw new IOException("Invalid STUN response.");

            uint responseType = BinaryPrimitives.ReadUInt16BigEndian(response);

            if (responseType != 0x0101)
                throw new IOException("Invalid STUN response type.");

            uint magicCookie = BinaryPrimitives.ReadUInt32BigEndian(response[4..]);

            if (magicCookie != Magic)
                throw new IOException("Invalid STUN magic cookie.");

            ulong queryId = BinaryPrimitives.ReadUInt64BigEndian(response.Slice(8, 8));

            if (_queryId != queryId)
                throw new IOException($"Transaction ID in response ({queryId}) is not equals source ID ({_queryId}).");

            for (int offset = RequestSize; offset < response.Length; offset += 4)
            {
                ushort attributeType = BinaryPrimitives.ReadUInt16BigEndian(response[offset..]);
                offset += 2;

                ushort attributeLength = BinaryPrimitives.ReadUInt16BigEndian(response[offset..]);
                offset += 2;

                if (attributeType == 0x0020)
                    return ParseXorMappedAddress(response.Slice(offset, attributeLength));

                offset += attributeLength;
            }

            throw new IOException("XOR-MAPPED-ADDRESS not found");
        }
        private static IPEndPoint ParseXorMappedAddress(Span<byte> data)
        {
            ushort xorPort = BinaryPrimitives.ReadUInt16BigEndian(data[2..]);
            ushort port = (ushort)(xorPort ^ (Magic >> 16));

            uint xorAddress = BinaryPrimitives.ReadUInt32BigEndian(data[4..]);
            long ipRaw = xorAddress ^ Magic;

            return new(ipRaw.ToIpAddress(), port);
        }
    }
}