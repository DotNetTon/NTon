namespace NTon.Adnl.TL;

/// <summary>
/// Message to create a channel.
/// </summary>
[TLSchema("adnl.message.createChannel key:int256 date:int = adnl.Message")]
public record AdnlCreateChannel : TLSchema<AdnlCreateChannel>, IAdnlMessage
{
    /// <summary>
    /// The public key of the channel key pair.
    /// </summary>
    public Hash Key { get; init; } = Hash.Zero;

    /// <summary>
    /// The date (Unix timestamp) of the creation of the channel key pair.
    /// </summary>
    public int Date { get; init; }

    /// <inheritdoc/>
    public AdnlCreateChannel() { }

    /// <inheritdoc/>
    public AdnlCreateChannel(ref TLReader reader)
    {
        Key = new(ref reader);
        Date = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Key.GetPayloadSize(false) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Key, false);
        writer.Write(Date);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AdnlCreateChannel(ref reader);
}