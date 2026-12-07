namespace NTon.Adnl.TL;

[TLSchema("adnl.message.reinit date:int = adnl.Message")]
public record AdnlReinit : TLSchema<AdnlReinit>, IAdnlMessage
{
    public int Date { get; init; }

    /// <inheritdoc/>
    public AdnlReinit() { }

    /// <inheritdoc/>
    public AdnlReinit(ref TLReader reader) => Date = reader.ReadInt32();
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Date);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AdnlReinit(ref reader);
}