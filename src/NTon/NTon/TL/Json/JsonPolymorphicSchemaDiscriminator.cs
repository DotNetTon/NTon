using System.Text;

namespace NTon.TL.Json;

public static class JsonPolymorphicSchemaDiscriminator
{
    /// <summary>
    /// The name of the JSON property that contains the type discriminator.
    /// </summary>
    public const string Name = "@type";
    
    /// <summary>
    /// Gets the UTF-8 encoded bytes of the discriminator property name.
    /// </summary>
    public static ReadOnlySpan<byte> NameUtf8 => Bytes;

    /// <summary>
    /// Cached UTF-8 encoded bytes of the discriminator property name.
    /// </summary>
    private static byte[] Bytes { get; } = Encoding.UTF8.GetBytes(Name);
}