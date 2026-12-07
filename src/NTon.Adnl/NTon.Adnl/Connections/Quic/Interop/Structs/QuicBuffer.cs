using System.Runtime.InteropServices;

namespace NTon.Adnl.Connections.Quic.Interop;

[StructLayout(LayoutKind.Sequential)]
public unsafe struct QuicBuffer
{
    public readonly Span<byte> Span => new(Buffer, (int)Length);
    public uint Length;
    public byte* Buffer;
}