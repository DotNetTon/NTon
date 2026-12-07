using NTon.DNS.TLB;
using NTon.TLB.Cells;

namespace NTon.DNS.Tests.TLBSchemas;

public class DnsAllEntriesTest
{
    [Fact]
    public void AllEntries()
    {
        string base64 = "te6ccgEBCAEA5wACASABAgFDv+TRL8/3fX/2VofmmGKG5JmOf8Wq9nKe97FC4E8L83rrwAMCAW4EBQBEdHN/6nryMl8KW2kIk5ydcvkttMDKUsyozixIuycIvxiFQQFBvyNRAUIc9uoZap8Fwq0zOZNkIOaNNz9bPcdFOAgVEOxuBgFBvy64EGwLEHtD9ik77A5vHgN1q9KHwxCD0JWGucF3aQ/6BwBJn9OAEHv6qlzG5TaOX5eZGIvXmM0i4EqxbR2OpPw3SAdB5jUAEABGrQFRZhjPbL6QBPaIPnQsmi48pT7QLj429M72KpjuHkSRdAA=";
        DnsRecordSet entries = Cell.FromBase64(base64).Load<DnsRecordSet>();

        Assert.Equal(3, entries.Count);
    }
}