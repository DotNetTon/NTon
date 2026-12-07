namespace NTon.FEC;

/// <summary>
/// Exposes a FEC protocol encoder.
/// </summary>
public interface IFecEncoder
{
    /// <summary>
    /// Generates a FEC symbol with specified sequence number.
    /// </summary>
    /// <param name="seqNo">The sequence number.</param>
    /// <returns>The generated FEC symbol.</returns>
    /// <exception cref="ArgumentOutOfRangeException"/>
    ReadOnlyMemory<byte> GenerateSymbol(int seqNo);

    /// <param name="destination">The buffer to receive the symbol data.</param>
    /// <inheritdoc cref="GenerateSymbol(int)"/>
    void GenerateSymbol(int seqNo, Span<byte> destination);
}