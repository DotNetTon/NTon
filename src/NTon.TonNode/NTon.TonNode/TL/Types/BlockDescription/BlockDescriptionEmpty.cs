using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.blockDescriptionEmpty = tonNode.BlockDescription")]
public record BlockDescriptionEmpty : TLSchema<BlockDescriptionEmpty>, IBlockDescription
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static BlockDescriptionEmpty Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}