using System.Reflection;
using System.Runtime.Serialization;
using System.Text;

namespace NTon.DNS;

/// <summary>
/// Provides extension methods for converting between <see cref="DnsRecordType"/> and <see cref="Hash"/>.
/// </summary>
public static class DnsRecordTypeExtension
{
    /// <summary>
    /// Computes SHA256 hash of the specified <see cref="DnsRecordType"/> value.
    /// </summary>
    /// <param name="recordType">The <see cref="DnsRecordType"/> value.</param>
    /// <returns>The <see cref="Hash"/> value associated with the specified <paramref name="recordType"/>.</returns>
    public static Hash ToHash(this DnsRecordType recordType)
    {
        string stringValue = GetEnumMemberValue(recordType);
        Hash hash = Hash.FromSha256Hash(Encoding.ASCII.GetBytes(stringValue));

        return hash;
    }
    private static string GetEnumMemberValue<T>(T value)
        where T : Enum
    {
        return typeof(T)
            .GetTypeInfo()
            .DeclaredMembers
            .SingleOrDefault(x => x.Name == value.ToString())!
            .GetCustomAttribute<EnumMemberAttribute>(false)!
            .Value!;
    }
}