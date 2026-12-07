using System.Text.Json.Serialization;

namespace NTon.Adnl.DHT.TL;

/// <summary>
/// Represents the TON DHT global configuration.
/// </summary>
[TLSchema("dht.config.global static_nodes:dht.nodes k:int a:int = dht.config.Global")]
public record DhtConfigGlobal : TLSchema<DhtConfigGlobal>, IDeserializableTLSchema
{
    /// <summary>
    /// The default value of the parameter K in TON DHT.
    /// </summary>
    public const int DefaultK = 6;

    /// <summary>
    /// The maximum value of the parameter K in TON DHT.
    /// </summary>
    public const int MaxK = 10;

    /// <summary>
    /// The default value of the parameter A in TON DHT.
    /// </summary>
    public const int DefaultA = 3;

    /// <summary>
    /// The maximum value of the parameter A in TON DHT.
    /// </summary>
    public const int MaxA = 10;

    /// <summary>
    /// <para>The parameter K - the width of search.</para>
    /// <para>The default value is <see cref="DefaultK"/>.</para>
    /// </summary>
    /// <inheritdoc cref="ThrowIfKIsInvalid"/>
    [JsonPropertyName("k")]
    public int K
    {
        get;
        init
        {
            ThrowIfKIsInvalid(value, nameof(K));

            field = value;
        }
    } = DefaultK;

    /// <summary>
    /// <para>The parameter A - the number of concurrent search requests.</para>
    /// <para>The default value is <see cref="DefaultA"/>.</para>
    /// </summary>
    /// <inheritdoc cref="ThrowIfKIsInvalid"/>
    [JsonPropertyName("a")]
    public int A
    {
        get;
        init
        {
            ThrowIfKIsInvalid(value, nameof(A));

            field = value;
        }
    } = DefaultA;

    /// <summary>
    /// <para>The list of the static DHT nodes.</para>
    /// <para>These nodes will be used to execute queries if no clients are connected to the DHT server.</para>
    /// <para>The default value is an empty list.</para>
    /// </summary>
    [JsonPropertyName("static_nodes")]
    public DhtNodes StaticNodes { get; init; } = DhtNodes.Empty;

    /// <inheritdoc/>
    public DhtConfigGlobal() { }

    /// <inheritdoc/>
    public DhtConfigGlobal(ref TLReader reader)
    {
        StaticNodes = new(ref reader);
        K = reader.ReadInt32();
        A = reader.ReadInt32();
    }
    public override int GetPayloadSize(bool withOpCode)
        => base.GetPayloadSize(withOpCode) + StaticNodes.GetPayloadSize(false) + 8;
    public override void Serialize(ref TLWriter writer, bool withOpCode)
    {
        base.Serialize(ref writer, withOpCode);
        writer.WriteSchema(StaticNodes, false);
        writer.Write(K);
        writer.Write(A);
    }
    public static IDeserializableTLSchema Deserialize(ref TLReader reader) => new DhtConfigGlobal(ref reader);

    /// <summary>
    /// Throws an <see cref="ArgumentOutOfRangeException"/> if the K parameter is out of range.
    /// </summary>
    /// <param name="value">The parameter K.</param>
    /// <param name="paramName">The name of the parameter that caused the exception.</param>
    /// <exception cref="ArgumentOutOfRangeException">Throw if the parameter value is out of range.</exception>
    public static void ThrowIfKIsInvalid(int value, string paramName)
    {
        if (value is <= 0 or > MaxK)
            throw new ArgumentOutOfRangeException(paramName, $"Must be between 1 and {MaxK}.");
    }

    /// <summary>
    /// Throws an <see cref="ArgumentOutOfRangeException"/> if the A parameter is out of range.
    /// </summary>
    /// <param name="value">The parameter A.</param>
    /// <param name="paramName">The name of the parameter that caused the exception.</param>
    /// <exception cref="ArgumentOutOfRangeException">Throw if the parameter value is out of range.</exception>
    public static void ThrowIfAIsInvalid(int value, string paramName)
    {
        if (value is <= 0 or > MaxA)
            throw new ArgumentOutOfRangeException(paramName, $"Must be between 1 and {MaxA}.");
    }
}