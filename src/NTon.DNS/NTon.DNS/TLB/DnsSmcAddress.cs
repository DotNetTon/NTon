using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.TLB;

namespace NTon.DNS.TLB;

[TLBSchema("dns_smc_address#9fd3 " +
    "smc_addr:MsgAddressInt " +
    "flags:(## 8) { flags <= 1 } " +
    "cap_list:flags . 0?SmcCapList " +
    "= DNSRecord"
)]
public record DnsSmcAddress : TLBSchema, ITypedDnsRecord<DnsSmcAddress>, IDnsRecord
{
    internal const ushort OpCode = 0x9FD3;
    public static DnsRecordType RecordType => DnsRecordType.Wallet;
    public static Hash RecordTypeHash => TypeHash.ValueAsHash;
    public static IVmStackValue RecordTypeStackValue => TypeHash;
    DnsRecordType IDnsRecord.RecordType => RecordType;
    public required MsgAddressStd SmcAddress { get; init; }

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
    private static readonly VmValueInt TypeHash = new(Hash.FromHex("e8d44050873dba865aa7c170ab4cce64d90839a34dcfd6cf71d14e0205443b1b"));

    /// <inheritdoc/>
    public DnsSmcAddress() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DnsSmcAddress(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt16(), ref slice);

        SmcAddress = slice.Load<MsgAddressStd>();
        Flags = slice.LoadUInt8();
    }
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt16(OpCode);
        builder.StoreSchema(SmcAddress);
        builder.StoreUInt8(Flags);
    }
    public static DnsSmcAddress Deserialize(ref CellSlice slice) => new(ref slice);
}