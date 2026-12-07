using System.Runtime.Serialization;
using NTon.Base.TLB.Stack;
using NTon.TLB;

namespace NTon.DNS.TLB;

[TLBSchema("dns_adnl_address#ad01 " +
    "adnl_addr:bits256 " +
    "flags:(## 8) { flags <= 1 } " +
    "proto_list:flags . 0?ProtoList " +
    "= DNSRecord"
)]
public record DnsAdnlAddress : TLBSchema, ITypedDnsRecord<DnsAdnlAddress>, IDnsRecord
{
    internal const ushort OpCode = 0xAD01;
    public static DnsRecordType RecordType => DnsRecordType.Site;
    public static Hash RecordTypeHash => TypeHash.ValueAsHash;
    public static IVmStackValue RecordTypeStackValue => TypeHash;
    DnsRecordType IDnsRecord.RecordType => RecordType;
    public Hash AdnlAddress { get; init; } = Hash.Zero;

    /// <exception cref="ArgumentOutOfRangeException"/>
    public byte Flags
    {
        get;
        init
        {
            ArgumentOutOfRangeException.ThrowIfGreaterThan(value, 1, nameof(Flags));

            field = value;
        }
    }

    /// <summary>
    /// SHA256 hash of a <see cref="EnumMemberAttribute.Value"/> of the <see cref="DnsRecordType.Site"/> member.
    /// </summary>
    private static readonly VmValueInt TypeHash = new(Hash.FromHex("fbae041b02c41ed0fd8a4efb039bc780dd6af4a1f0c420f42561ae705dda43fe"));

    /// <inheritdoc/>
    public DnsAdnlAddress() { }

    /// <inheritdoc/>
    public DnsAdnlAddress(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt16(), ref slice);

        AdnlAddress = new(ref slice);
        Flags = slice.LoadUInt8();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt16(OpCode);
        builder.StoreSchema(AdnlAddress);
        builder.StoreUInt8(Flags);
    }
    public static DnsAdnlAddress Deserialize(ref CellSlice slice) => new(ref slice);
}