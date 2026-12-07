using NTon.Base.TL.Keys;

namespace NTon.Adnl.TL;

/// <summary>
/// Represents a structure that contains a <see cref="IPublicKey"/> hash.
/// </summary>
[TLSchema("adnl.id.short id:int256 = adnl.id.Short")]
public record IdShort : TLSchema<IdShort>, IDeserializableTLSchema
{
    /// <summary>
    /// The <see cref="IPublicKey"/> hash.
    /// </summary>
    public Hash Id { get; init; } = Hash.Zero;

    /// <inheritdoc/>
    public IdShort() { }

    /// <inheritdoc/>
    public IdShort(ref TLReader reader) => Id = new(ref reader);
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Id.GetPayloadSize(false);
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Id, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new IdShort(ref reader);
}