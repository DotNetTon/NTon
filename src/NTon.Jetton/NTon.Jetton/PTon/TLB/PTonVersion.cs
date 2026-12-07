using System.Text;
using NTon.Base.TLB.Stack;

namespace NTon.Jetton.PTon.TLB;

/// <summary>
/// The structure containing Router version.
/// </summary>
public record PTonVersion : VmStackSchema, IDeserializableVmStackSchema<PTonVersion>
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
    public PTonVersion() { }

    /// <inheritdoc/>
    public PTonVersion(ref VmStackReader reader) : base(ref reader)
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
    public static PTonVersion Deserialize(ref VmStackReader reader) => new(ref reader);
}