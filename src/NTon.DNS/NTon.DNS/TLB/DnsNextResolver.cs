using System.Diagnostics.CodeAnalysis;
using System.Runtime.Serialization;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.TLB;

namespace NTon.DNS.TLB;

[TLBSchema("dns_next_resolver#ba93 resolver:MsgAddressInt = DNSRecord")]
public record DnsNextResolver : TLBSchema, ITypedDnsRecord<DnsNextResolver>, IDnsRecord
{
    internal const ushort OpCode = 0xBA93;
    public static DnsRecordType RecordType => DnsRecordType.NextResolver;
    public static Hash RecordTypeHash => TypeHash.ValueAsHash;
    public static IVmStackValue RecordTypeStackValue => TypeHash;
    DnsRecordType IDnsRecord.RecordType => RecordType;
    public required MsgAddressStd Resolver { get; init; }

    /// <summary>
    /// SHA256 hash of a <see cref="EnumMemberAttribute.Value"/> of the <see cref="DnsRecordType.NextResolver"/> member.
    /// </summary>
    private static readonly VmValueInt TypeHash = new(Hash.FromHex("19f02441ee588fdb26ee24b2568dd035c3c9206e11ab979be62e55558a1d17ff"));

    /// <inheritdoc/>
    public DnsNextResolver() { }

    /// <inheritdoc/>
    [SetsRequiredMembers]
    public DnsNextResolver(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt16(), ref slice);

        Resolver = slice.Load<MsgAddressStd>();
    }
    public override int GetPayloadSize() => 16 + Resolver.GetPayloadSize();
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt16(OpCode);
        builder.StoreSchema(Resolver);
    }
    public static DnsNextResolver Deserialize(ref CellSlice slice) => new(ref slice);
}