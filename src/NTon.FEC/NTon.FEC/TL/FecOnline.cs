using NTon.TL;

namespace NTon.FEC.TL;

/// <summary>
/// Represents a TL schema describing the FEC Online transmission information.
/// </summary>
[TLSchema("fec.online data_size:int symbol_size:int symbols_count:int = fec.Type")]
public record FecOnline : FecType<FecOnline>, IFecType
{
    public IFecProtocol FecProtocol => throw new NotImplementedException(nameof(FecOnline));

    /// <inheritdoc/>
    public FecOnline() { }

    /// <inheritdoc/>
    public FecOnline(int dataSize) : base(dataSize) { }

    /// <inheritdoc/>
    public FecOnline(ref TLReader reader) : base(ref reader) { }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new FecOnline(ref reader);
}