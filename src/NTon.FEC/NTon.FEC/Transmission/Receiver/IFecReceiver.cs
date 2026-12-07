namespace NTon.FEC;

/// <summary>
/// Exposes a FEC receiver provider.
/// </summary>
public interface IFecReceiver : IFecTransmitter
{
    /// <summary>
    /// The total number of symbols that was received before it was possible to decode data.
    /// </summary>
    int ReceivedCount { get; }

    /// <summary>
    /// The latest sequence number of a symbol that was received before it was possible to decode data.
    /// </summary>
    int MaxSeqNo { get; }

    /// <summary>
    /// The total number of symbols that was received after it was possible to decode data.
    /// </summary>
    int OverloadCount { get; }

    /// <summary>
    /// The latest sequence number of a symbol that was received after it was possible to decode data.
    /// </summary>
    int OverloadSeqNo { get; }

    /// <returns>
    /// This method will return <see cref="bool">true</see> only once when the received symbols are enough to decode the data.
    /// this behavior is necessary to trigger the <see cref="Decode()"/> in the external implementation once.
    /// </returns>
    /// <inheritdoc cref="IFecDecoder.AddSymbol(int, ReadOnlyMemory{byte}, bool)"/>
    bool AddSymbol(int seqNo, ReadOnlyMemory<byte> data, bool copy = true);

    /// <inheritdoc cref="IFecDecoder.Decode()"/>
    byte[] Decode();

    /// <inheritdoc cref="IFecDecoder.Decode(Span{byte})"/>
    int Decode(Span<byte> destination);
}