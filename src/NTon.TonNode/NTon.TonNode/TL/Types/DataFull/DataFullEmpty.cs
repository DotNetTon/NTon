using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.dataFullEmpty = tonNode.DataFull")]
public record DataFullEmpty : TLSchema<DataFullEmpty>, IDataFull
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static DataFullEmpty Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}