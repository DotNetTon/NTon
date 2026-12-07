using NTon.TLB;

namespace NTon.Base.TLB.Storage;

[TLBSchema("storage_extra_none$000 = StorageExtraInfo")]
public record StorageExtraNone : StorageExtra
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static StorageExtraNone Instance { get; } = new();

    /// <inheritdoc/>
    public StorageExtraNone() { }
    public override int GetPayloadSize() => 3;
    public override void Serialize(ref CellBuilder builder) => builder.StoreBits(false, 3); // storage_extra_none$000
}