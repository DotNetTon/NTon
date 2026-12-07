using NTon.TL;

namespace NTon.TonNode.TL;

[TLSchema("tonNode.archiveNotFound = tonNode.ArchiveInfo")]
public record ArchiveNotFound : TLSchema<ArchiveNotFound>, ITonNodeArchive
{
    /// <summary>
    /// The instance of this object.
    /// </summary>
    public static ArchiveNotFound Instance { get; } = new();
    public static IDeserializableTLSchema Deserialize(ref TLReader _) => Instance;
}