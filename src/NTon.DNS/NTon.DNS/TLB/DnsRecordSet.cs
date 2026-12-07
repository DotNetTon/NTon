using System.Collections.Frozen;
using NTon.Base.TLB;
using NTon.Base.TLB.HashMaps;
using NTon.TLB;

namespace NTon.DNS.TLB;

[TLBSchema("_ (HashmapE 256 ^DNSRecord) = DNS_RecordSet")]
public class DnsRecordSet : HashMap<Hash, Ref<IDnsRecord>>, IDeserializableTLBSchema<DnsRecordSet>
{
    /// <inheritdoc/>
    public DnsRecordSet() : base(Hash.BitsSize) { }

    /// <inheritdoc/>
    public DnsRecordSet(int capacity) : base(Hash.BitsSize, capacity) { }

    /// <inheritdoc/>
    public DnsRecordSet(ICollection<KeyValuePair<Hash, Ref<IDnsRecord>>> values) : base(values, Hash.BitsSize) { }

    /// <inheritdoc/>
    public DnsRecordSet(ref CellSlice slice) : base(ref slice, Hash.BitsSize) { }
    public IReadOnlyDictionary<DnsRecordType, IDnsRecord> ToCategoryDictionary()
    {
        Dictionary<DnsRecordType, IDnsRecord> dict = new(Count);

        foreach (Ref<IDnsRecord> value in Values)
            dict.Add(value.Value.RecordType, value.Value);

        return dict.ToFrozenDictionary();
    }
    public new static DnsRecordSet Deserialize(ref CellSlice slice) => new(ref slice);
}