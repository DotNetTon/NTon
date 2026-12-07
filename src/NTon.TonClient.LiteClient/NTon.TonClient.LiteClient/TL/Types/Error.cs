using System.Text;
using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// Represents a Lite server error.
/// </summary>
[TLSchema("liteServer.error code:int message:string = liteServer.Error")]
public record Error : TLSchema<Error>, ILiteServerResponse
{
    /// <summary>
    /// The error code returned by the Lite server.
    /// </summary>
    public int Code { get; init; }

    /// <summary>
    /// The error message returned by the Lite server.
    /// </summary>
    public string Message { get; init; } = string.Empty;

    /// <inheritdoc/>
    public Error() { }

    /// <inheritdoc/>
    public Error(ref TLReader reader)
    {
        Code = reader.ReadInt32();
        Message = reader.ReadString(Encoding.ASCII);
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + TLArray.GetSize(Message.Length) + 4;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write(Code);
        writer.Write(Message, Encoding.ASCII);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new Error(ref reader);
}