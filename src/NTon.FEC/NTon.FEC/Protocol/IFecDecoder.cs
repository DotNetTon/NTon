namespace NTon.FEC;

/// <summary>
/// Exposes a FEC protocol decoder.
/// </summary>
public interface IFecDecoder
{
    /// <summary>
    /// Adds symbol to FEC decoder.
    /// </summary>
    /// <param name="seqNo">The sequence number of the symbol.</param>
    /// <param name="data">The symbol data.</param>
    /// <param name="copy">If true, <paramref name="data"/> will be copied and added to the decoder; otherwise, origin data will be added.</param>
    /// <returns><see cref="bool">true</see>, if the number of added symbols is enough to decode data; otherwise, <see cref="bool">false</see>.</returns>
    bool AddSymbol(int seqNo, ReadOnlyMemory<byte> data, bool copy = true);

    /// <summary>
    /// Decodes received symbols.
    /// </summary>
    /// <returns>The received data.</returns>
    /// <exception cref="Exception"/>
    byte[] Decode();

    /// <param name="destination">The buffer to receive data.</param>
    /// <returns>The number of written bytes.</returns>
    /// <exception cref="ArgumentException"/>
    /// <inheritdoc cref="Decode()"/>
    int Decode(Span<byte> destination);
}