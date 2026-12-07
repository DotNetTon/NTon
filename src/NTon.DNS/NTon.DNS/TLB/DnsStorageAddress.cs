using System.Runtime.Serialization;
using NTon.Base.TLB.Stack;
using NTon.TLB;

namespace NTon.DNS.TLB;

[TLBSchema("dns_storage_address#7473 bag_id:bits256 = DNSRecord")]
public record DnsStorageAddress : TLBSchema, ITypedDnsRecord<DnsStorageAddress>, IDnsRecord
{
    internal const ushort OpCode = 0x7473;
    public static DnsRecordType RecordType => DnsRecordType.Storage;
    public static Hash RecordTypeHash => TypeHash.ValueAsHash;
    public static IVmStackValue RecordTypeStackValue => TypeHash;
    DnsRecordType IDnsRecord.RecordType => RecordType;
    public Hash BagId { get; init; } = Hash.Zero;

    /// <summary>
    /// SHA256 hash of a <see cref="EnumMemberAttribute.Value"/> of the <see cref="DnsRecordType.Storage"/> member.
    /// </summary>
    private static readonly VmValueInt TypeHash = new(Hash.FromHex("49a25f9feefaffecad0fcd30c50dc9331cff8b55ece53def6285c09e17e6f5d7"));

    /// <inheritdoc/>
    public DnsStorageAddress() { }

    /// <inheritdoc/>
    public DnsStorageAddress(ref CellSlice slice) : base(ref slice)
    {
        OpCodeTLBSchemaExtensions.AssertOpCode(OpCode, slice.LoadUInt16(), ref slice);

        BagId = new(ref slice);
    }
    public override int GetPayloadSize() => 272;
    public override void Serialize(ref CellBuilder builder)
    {
        builder.StoreUInt16(OpCode);
        builder.StoreSchema(BagId);
    }
    public static DnsStorageAddress Deserialize(ref CellSlice slice) => new(ref slice);
}