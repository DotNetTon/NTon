using NTon.TL;

namespace NTon.FEC.TL;

/// <summary>
/// Represents a TL schema describing the FEC protocol and transmission information.
/// </summary>
public abstract record FecType<TSelf> : TLSchema<TSelf>
    where TSelf : TLSchema<TSelf>
{
    /// <inheritdoc cref="IFecType.DataSize"/>
    public int DataSize { get; init; }

    /// <inheritdoc cref="IFecType.SymbolSize"/>
    public int SymbolSize { get; init; }

    /// <inheritdoc cref="IFecType.SymbolsCount"/>
    public int SymbolsCount { get; init; }

    /// <inheritdoc/>
    public FecType() { }

    /// <summary>
    /// Initializes a new instance of a TL schema with specified parameters.
    /// </summary>
    /// <param name="dataSize"><inheritdoc cref="DataSize" path="/summary"/></param>
    public FecType(int dataSize)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(dataSize);

        DataSize = dataSize;
        SymbolSize = IFecType.DefaultSymbolSize;
        SymbolsCount = (dataSize + IFecType.DefaultSymbolSize - 1) / IFecType.DefaultSymbolSize;
    }

    /// <inheritdoc/>
    public FecType(ref TLReader reader)
    {
        DataSize = reader.ReadInt32();
        SymbolSize = reader.ReadInt32();
        SymbolsCount = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 12;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(DataSize);
        writer.Write(SymbolSize);
        writer.Write(SymbolsCount);
    }
}