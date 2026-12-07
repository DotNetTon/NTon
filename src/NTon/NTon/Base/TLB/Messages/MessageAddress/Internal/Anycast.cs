using System.Text.Json.Serialization;
using NTon.TLB;

namespace NTon.Base.TLB.Messages;

/// <summary>
/// Represents an additional address data.
/// <para>Currently, do not used in ordinary internal messages.</para>
/// </summary>
[TLBSchema("anycast_info$_ depth:(#<= 30) { depth >= 1 } rewrite_pfx:(bits depth) = Anycast")]
public record Anycast : TLBSchema, IDeserializableTLBSchema<Anycast>
{
    [JsonPropertyName("depth")]
    public byte Depth
    {
        get;
        init
        {
            if (value is < 1 or > 30)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(Depth),
                    value,
       "Must be greater than or equal 1 or less than or equal to 30."
                );
            }

            field = value;
        }
    }

    [JsonPropertyName("rewrite_pfx")]
    public uint RewritePrefix { get; init; }

    /// <inheritdoc/>
    public Anycast() { }

    /// <inheritdoc/>
    public Anycast(ref CellSlice slice)
    {
        Depth = slice.LoadUInt8(5);
        RewritePrefix = slice.LoadUInt32(Depth);
    }
    public override int GetPayloadSize() => 37;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt8(Depth, 5);
        builder.StoreUInt32(RewritePrefix, Depth);
    }
    public static Anycast Deserialize(ref CellSlice slice) => new(ref slice);
}