namespace NTon.Adnl.TL;

public abstract record PingPong<T> : TLSchema<T>, IPingPong
    where T : PingPong<T>
{
    public long Id { get; init; }

    /// <inheritdoc/>
    public PingPong() { }

    /// <summary>
    /// Initializes a new instance of a TL schema with specified ping/pong ID.
    /// </summary>
    /// <param name="id">The ping/pong ID.</param>
    public PingPong(long id) => Id = id;

    /// <inheritdoc/>
    public PingPong(ref TLReader reader) => Id = reader.ReadInt64();
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Id);
    }
}