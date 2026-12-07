using System.Diagnostics.CodeAnalysis;
using NTon.Base.TLB.Stack;
using NTon.Crypto;
using NTon.TL;
using NTon.TL.Lazy;
using NTon.TonNode.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// The request to execute the GET method of the smart contract.
/// </summary>
[TLSchema("liteServer.runSmcMethod " +
    "mode:# " +
    "id:tonNode.blockIdExt " +
    "account:liteServer.accountId " +
    "method_id:long " +
    "params:bytes " +
    "= liteServer.RunMethodResult"
)]
public record RunSmcMethod : TLSchema<RunSmcMethod>, ILiteServerRequest<RunMethodResult>
{
    public RunMethodMode Mode { get; init; }
    public required TonNodeBlockIdExt Id { get; init; }
    public required AccountId Account { get; init; }
    public string Method
    {
        get;
        init
        {
            field = value;
            _methodId = Crc16.ComputeChecksum(value) | 0x10000;
        }
    } = string.Empty;
    public long MethodId { get => _methodId; init => _methodId = value; }
    public LazyTLBSchema<VmStack>? Params { get; init; }

    private readonly long _methodId;

    /// <inheritdoc/>
    public RunSmcMethod() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public RunSmcMethod(ref TLReader reader)
    {
        Mode = (RunMethodMode)reader.ReadUInt32();
        Id = new(ref reader);
        Account = new(ref reader);
        _methodId = reader.ReadInt64();
        Params = new(ref reader);
    }
    public override int GetPayloadSize(bool withOpCode)
    {
        return
            base.GetPayloadSize(withOpCode) +
            12 +
            Id.GetPayloadSize(false) +
            Account.GetPayloadSize(false) +
            (Params?.PayloadSize ?? TLArray.BlockBytesSize);
    }
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.Write((uint)Mode);
        writer.WriteSchema(Id, false);
        writer.WriteSchema(Account, false);
        writer.Write(_methodId);

        if (Params is not null)
            Params.Serialize(ref writer);
        else
            writer.WriteTLArray([]);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new RunSmcMethod(ref reader);
}