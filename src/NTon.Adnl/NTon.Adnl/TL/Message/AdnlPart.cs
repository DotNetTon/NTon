namespace NTon.Adnl.TL;

[TLSchema("adnl.message.part hash:int256 total_size:int offset:int data:bytes = adnl.Message")]
public record AdnlPart : TLSchema<AdnlPart>, IAdnlMessage
{
    public Hash Hash { get; init; } = Hash.Zero;
    public int TotalSize { get; init; }
    public int Offset { get; init; }
    public ByteArray Data { get; init; } = ByteArray.Empty;

    /// <inheritdoc/>
    public AdnlPart() { }

    /// <inheritdoc/>
    public AdnlPart(ref TLReader reader)
    {
        Hash = new(ref reader);
        TotalSize = reader.ReadInt32();
        Offset = reader.ReadInt32();
        Data = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + Hash.GetPayloadSize(false) + Data.GetPayloadSize(false) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(Hash, false);
        writer.Write(TotalSize);
        writer.Write(Offset);
        writer.WriteSchema(Data, false);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new AdnlPart(ref reader);
}