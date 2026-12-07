using System.Text;
using NTon.Base.TLB.Stack;

namespace NTon.Dex.StonFi.TLB;

/// <summary>
/// The structure containing Router version.
/// </summary>
public record RouterV2Version : VmStackSchema, IDeserializableVmStackSchema<RouterV2Version>
{
    /// <summary>
    /// Major version.
    /// </summary>
    public uint Major { get; init; }

    /// <summary>
    /// Minor version
    /// </summary>
    public uint Minor { get; init; }

    /// <summary>
    /// Contains additional version info.
    /// </summary>
    public string Development { get; init; } = string.Empty;

    /// <inheritdoc/>
    public RouterV2Version() { }

    /// <inheritdoc/>
    public RouterV2Version(ref VmStackReader reader) : base(ref reader)
    {
        Major = reader.LoadInteger<uint>();
        Minor = reader.LoadInteger<uint>();
        Development = reader.LoadString(Encoding.ASCII);
    }
    public override void Serialize(ref VmStackWriter writer)
    {
        writer.StoreInteger(Major);
        writer.StoreInteger(Minor);
        writer.StoreString(Development, Encoding.ASCII);
    }
    public static RouterV2Version Deserialize(ref VmStackReader reader) => new(ref reader);
}