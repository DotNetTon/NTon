using NTon.Base.TLB.Stack;
using NTon.TLB;

namespace NTon.DNS.TLB;

public interface ITypedDnsRecord<out T> : IDeserializableTLBSchema<T>
    where T : IDeserializableTLBSchema<T>
{
    /// <summary>
    /// The DNS record type.
    /// </summary>
    static abstract DnsRecordType RecordType { get; }

    /// <summary>
    /// The SHA256 hash representation of the <see cref="RecordType"/> value.
    /// </summary>
    static abstract Hash RecordTypeHash { get; }

    /// <summary>
    /// The <see cref="IVmStackValue"/> representation of the <see cref="RecordType"/> value.
    /// </summary>
    static abstract IVmStackValue RecordTypeStackValue { get; }
}