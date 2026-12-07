using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// Represents a Lite server <see cref="IQueryPrefix">prefix</see> that tells the Lite server to wait for
/// a masterchain block with the specified sequence number to fulfill the request.
/// </summary>
[TLSchema("liteServer.waitMasterchainSeqno seqno:int timeout_ms:int = Object")]
public record WaitMasterchainSeqno :
    TLSchema<WaitMasterchainSeqno>,
    IDeserializableTLSchema,
    IQueryPrefix
{
    /// <summary>
    /// The sequence number of a masterchain block for waiting.
    /// </summary>
    public uint SeqNo { get; init; }

    /// <summary>
    /// The timeout of awaiting.
    /// </summary>
    public TimeSpan Timeout { get; init; }

    /// <inheritdoc/>
    public WaitMasterchainSeqno() { }

    /// <inheritdoc/>
    public WaitMasterchainSeqno(ref TLReader reader)
    {
        SeqNo = reader.ReadUInt32();
        Timeout = TimeSpan.FromMilliseconds(reader.ReadInt32());
    }
    public override int GetPayloadSize(bool withOpCode) => base.GetPayloadSize(withOpCode) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(SeqNo);
        writer.Write((int)Timeout.TotalMilliseconds);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new WaitMasterchainSeqno(ref reader);
}