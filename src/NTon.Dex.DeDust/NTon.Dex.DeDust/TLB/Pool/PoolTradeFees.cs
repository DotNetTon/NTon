using NTon.Base.TLB.Stack;

namespace NTon.Dex.DeDust.TLB;

/// <summary>
/// A trading fee details of a pool.
/// </summary>
public readonly record struct PoolTradeFees : IDeserializableVmStackSchema<PoolTradeFees>
{
    public int Numerator { get; init; }
    public int Denominator { get; init; }

    /// <inheritdoc cref="VmStackSchema(ref VmStackReader)"/>
    public PoolTradeFees(ref VmStackReader reader)
    {
        Numerator = reader.LoadInteger<int>();
        Denominator = reader.LoadInteger<int>();
    }
    public decimal GetPercent() => (decimal)Numerator / Denominator;
    public void Serialize(ref VmStackWriter writer)
    {
        writer.StoreInteger(Numerator);
        writer.StoreInteger(Denominator);
    }
    public static PoolTradeFees Deserialize(ref VmStackReader reader) => new(ref reader);
}