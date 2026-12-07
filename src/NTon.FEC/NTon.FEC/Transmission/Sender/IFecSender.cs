namespace NTon.FEC;

/// <summary>
/// Exposes a FEC sender provider.
/// </summary>
public interface IFecSender : IFecTransmitter
{
    int MaxConfirmedSeqNo { get; }

    /// <inheritdoc cref="IFecEncoder.GenerateSymbol(int)"/>
    ReadOnlyMemory<byte> GenerateSymbol(int seqNo);

    /// <inheritdoc cref="IFecEncoder.GenerateSymbol(int, Span{byte})"/>
    void GenerateSymbol(int seqNo, Span<byte> destination);
    void OnConfirm(int seqNo);
}