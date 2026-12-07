using NTon.TL;

namespace NTon.FEC.TL;

/// <summary>
/// Represents a TL schema describing the FEC Round Robin transmission information.
/// </summary>
[TLSchema("fec.roundRobin data_size:int symbol_size:int symbols_count:int = fec.Type")]
public record FecRoundRobin : FecType<FecRoundRobin>, IFecType
{
    public IFecProtocol FecProtocol => throw new NotImplementedException(nameof(FecRoundRobin));

    /// <inheritdoc/>
    public FecRoundRobin() { }

    /// <inheritdoc/>
    public FecRoundRobin(int dataSize) : base(dataSize) { }

    /// <inheritdoc/>
    public FecRoundRobin(ref TLReader reader) : base(ref reader) { }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new FecRoundRobin(ref reader);
}