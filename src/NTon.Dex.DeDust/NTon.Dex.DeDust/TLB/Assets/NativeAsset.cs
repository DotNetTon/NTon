using NTon.TLB;

namespace NTon.Dex.DeDust.TLB;

[TLBSchema("native$0000 = Asset")]
public record NativeAsset : Asset
{
    internal const byte OpCode = 0x0;

    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static NativeAsset Instance { get; } = new();

    /// <inheritdoc/>
    public NativeAsset() { }
    public override int GetPayloadSize() => 4;
    public override void Serialize(ref CellBuilder builder) => builder.StoreUInt8(OpCode, 4);
}