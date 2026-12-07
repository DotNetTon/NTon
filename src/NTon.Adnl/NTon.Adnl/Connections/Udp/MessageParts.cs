using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using NTon.Adnl.TL;

namespace NTon.Adnl.Connections.Udp;

public class MessageParts
{
    public int Count => _parts.Count;

    private readonly Lock _syncRoot = new();
    private readonly Dictionary<Hash, Parts> _parts = [];
    public bool Post(AdnlPart part, [NotNullWhen(true)] out ReadOnlyMemory<byte>? data)
    {
        lock (_syncRoot)
        {
            if (!_parts.TryGetValue(part.Hash, out Parts? parts))
            {
                parts = new(part.Hash, part.TotalSize);
                _parts.Add(part.Hash, parts);
            }

            if (parts.Post(part, out data))
            {
                _parts.Remove(part.Hash);

                return true;
            }

            return false;
        }
    }
    private class Parts(Hash hash, int totalSize)
    {
        public Hash Hash { get; } = hash;
        public int TotalSize => _data.Length;
        public int BytesWrited { get; private set; }
        public bool Fulfilled => BytesWrited >= TotalSize;

        private readonly byte[] _data = new byte[totalSize];
        public bool Post(AdnlPart part, [NotNullWhen(true)] out ReadOnlyMemory<byte>? data)
        {
            part.Data.Span.CopyTo(_data.AsSpan(part.Offset));
            BytesWrited += part.Data.Length;

            if (Fulfilled)
            {
                Span<byte> hash = stackalloc byte[SHA256.HashSizeInBytes];
                SHA256.HashData(_data, hash);

                if (!Hash.AsSpan().SequenceEqual(hash))
                    throw new Exception("Partial message is corrupted.");

                data = _data;

                return true;
            }

            data = null;

            return false;
        }
    }
}