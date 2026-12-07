using NTon.TL;

namespace NTon.FEC.TL;

/// <summary>
/// Represents a TL schema describing the FEC RaptorQ transmission information.
/// </summary>
[TLSchema("fec.raptorQ data_size:int symbol_size:int symbols_count:int = fec.Type")]
public record FecRaptorQ : FecType<FecRaptorQ>, IFecType
{
    public IFecProtocol FecProtocol => RaptorQ;

    private static readonly TonRaptorQ RaptorQ = TonRaptorQ.Instance;

    /// <inheritdoc/>
    public FecRaptorQ() { }

    /// <inheritdoc/>
    public FecRaptorQ(int dataSize) : base(dataSize) { }

    /// <inheritdoc/>
    public FecRaptorQ(ref TLReader reader) : base(ref reader) { }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new FecRaptorQ(ref reader);
}