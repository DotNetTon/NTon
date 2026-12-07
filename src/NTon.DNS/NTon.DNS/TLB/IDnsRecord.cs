using NTon.TLB;

namespace NTon.DNS.TLB;

public interface IDnsRecord : IDeserializableTLBSchema<IDnsRecord>
{
    DnsRecordType RecordType { get; }
    static IDnsRecord IDeserializableTLBSchema<IDnsRecord>.Deserialize(ref CellSlice slice)
    {
        ushort opCode = slice.PreloadUInt16();

        return opCode switch
        {
            DnsNextResolver.OpCode => new DnsNextResolver(ref slice),
            DnsSmcAddress.OpCode => new DnsSmcAddress(ref slice),
            DnsAdnlAddress.OpCode => new DnsAdnlAddress(ref slice),
            DnsStorageAddress.OpCode => new DnsStorageAddress(ref slice),
            _ => throw OpCodeTLBSchemaExtensions.OpCodeInvalidException(
                [
                    DnsNextResolver.OpCode,
                    DnsSmcAddress.OpCode,
                    DnsAdnlAddress.OpCode,
                    DnsStorageAddress.OpCode
                ],
                opCode,
                ref slice
            )
        };
    }
}