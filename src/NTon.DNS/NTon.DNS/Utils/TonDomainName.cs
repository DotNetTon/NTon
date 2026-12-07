using System.Text;
using NTon.Base.TLB.Stack;
using NTon.TLB.Cells;

namespace NTon.DNS;

public static class TonDomainName
{
    /// <summary>
    /// The zero byte of the domain name.
    /// </summary>
    private const string ZeroByte = "\0";

    /// <summary>
    /// Serializes domain name to a <see cref="VmValueCellSlice"/>.
    /// </summary>
    /// <param name="domainName">The domain name.</param>
    /// <returns>The serialized domain name.</returns>
    /// <exception cref="ArgumentException"/>
    /// <inheritdoc cref="Encoding.GetBytes(string)"/>
    public static VmValueCellSlice ToVmStackValue(string domainName)
    {
        ArgumentException.ThrowIfNullOrEmpty(domainName);

        byte[] buffer;

        if (domainName == ".")
        {
            buffer = [0];
        }
        else
        {
            string[] domainPair = domainName.ToLower().Split('.');

            foreach (string domainPart in domainPair)
            {
                if (domainPart.Length == 0)
                    throw new ArgumentException("Domain name cannot have an empty component.", nameof(domainName));
            }

            string rawDomain = string.Join(ZeroByte, domainPair.Reverse()) + ZeroByte;
            buffer = Encoding.UTF8.GetBytes(rawDomain);
        }

        return new(new Cell(buffer));
    }
}