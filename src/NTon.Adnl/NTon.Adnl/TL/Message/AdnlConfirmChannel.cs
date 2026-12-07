namespace NTon.Adnl.TL;

/// <summary>
/// Message about successful channel creation.
/// </summary>
[TLSchema("adnl.message.confirmChannel key:int256 peer_key:int256 date:int = adnl.Message")]
public record AdnlConfirmChannel : TLSchema<AdnlConfirmChannel>, IAdnlMessage
{
    /// <summary>
    /// The public key of the channel key pair.
    /// </summary>
    public Hash Key { get; init; } = Hash.Zero;

    /// <summary>
    /// The public key (<see cref="AdnlCreateChannel.Key"/>) of the channel creator.
    /// </summary>
    public Hash PeerKey { get; init; } = Hash.Zero;

    /// <summary>
    /// The date (Unix timestamp) of the creation of the channel key pair.
    /// </summary>
    public int Date { get; init; }

    /// <inheritdoc/>
    public AdnlConfirmChannel() { }

    /// <inheritdoc/>
    public AdnlConfirmChannel(ref TLReader reader)
    {
        Key = new(ref reader);
        PeerKey = new(ref reader);
        Date = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            Key.GetPayloadSize(false) +
            PeerKey.GetPayloadSize(false) +
            4;
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Key, false);
        writer.WriteSchema(PeerKey, false);
        writer.Write(Date);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AdnlConfirmChannel(ref reader);
}