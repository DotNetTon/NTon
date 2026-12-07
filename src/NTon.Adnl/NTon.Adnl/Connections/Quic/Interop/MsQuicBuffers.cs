using System.Runtime.InteropServices;

namespace NTon.Adnl.Connections.Quic.Interop;

public unsafe struct MsQuicBuffers : IDisposable
{
    // Native memory block which holds the pinned memory pointers from _handles and can be passed to MsQuic as QUIC_BUFFER*.
    public QuicBuffer* Buffers { get; private set; }

    // Number of QUIC_BUFFER instance currently allocated in _buffers, so that we can reuse the memory instead of reallocating.
    public int Count { get; private set; }
    private void FreeNativeMemory()
    {
        QuicBuffer* buffers = Buffers;
        Buffers = null;
        Count = 0;
        NativeMemory.Free(buffers);
    }
    private void Reserve(int count)
    {
        if (count > Count)
        {
            FreeNativeMemory();
            Buffers = (QuicBuffer*)NativeMemory.AllocZeroed((nuint)count, (nuint)sizeof(QuicBuffer));
            Count = count;
        }
    }
    private void SetBuffer(int index, ReadOnlyMemory<byte> buffer)
    {
        Buffers[index].Buffer = (byte*)NativeMemory.Alloc((nuint)buffer.Length, sizeof(byte));
        Buffers[index].Length = (uint)buffer.Length;
        buffer.Span.CopyTo(Buffers[index].Span);
    }

    /// <summary>
    /// Initializes QUIC_BUFFER* with data from inputs, converted via toBuffer.
    /// Note that the struct either needs to be freshly created via new or previously cleaned up with Reset.
    /// </summary>
    /// <param name="inputs">Inputs to get their byte array, copy them to be passed to MsQuic as QUIC_BUFFER*.</param>
    /// <param name="toBuffer">Method extracting byte array from the inputs, e.g. applicationProtocol.Protocol.</param>
    /// <typeparam name="T">The type of the inputs.</typeparam>
    public void Initialize<T>(IList<T> inputs, Func<T, ReadOnlyMemory<byte>> toBuffer)
    {
        Reserve(inputs.Count);
        for (int i = 0; i < inputs.Count; ++i)
        {
            SetBuffer(i, toBuffer(inputs[i]));
        }
    }

    /// <summary>
    /// Initializes QUIC_BUFFER* with the provided buffer.
    /// Note that the struct either needs to be freshly created via new or previously cleaned up with Reset.
    /// </summary>
    /// <param name="buffer">Buffer to be passed to MsQuic as QUIC_BUFFER*.</param>
    public void Initialize(ReadOnlyMemory<byte> buffer)
    {
        Reserve(1);
        SetBuffer(0, buffer);
    }

    /// <summary>
    /// Release the native memory of individual buffers and allows reuse of this struct.
    /// </summary>
    public void Reset()
    {
        for (int i = 0; i < Count; ++i)
        {
            if (Buffers[i].Buffer is null)
            {
                break;
            }

            byte* buffer = Buffers[i].Buffer;
            Buffers[i].Buffer = null;
            Buffers[i].Length = 0;
            NativeMemory.Free(buffer);
        }
    }

    /// <summary>
    /// Releases all the native memory.
    /// </summary>
    public void Dispose()
    {
        Reset();
        FreeNativeMemory();
    }
}