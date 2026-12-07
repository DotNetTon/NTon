using NTon.TLB;

namespace NTon.Base.TLB.Config;

/// <summary>
/// Exposes a blockchain configuration parameter.
/// </summary>
/// <seealso href="https://docs.ton.org/foundations/config"/>
public interface IConfigParam : ITLBSchema
{
    /// <summary>
    /// The key of the config.
    /// </summary>
    public static abstract int Key { get; }
}