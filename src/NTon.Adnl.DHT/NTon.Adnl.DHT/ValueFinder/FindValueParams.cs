using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT;

/// <summary>
/// Represents parameters for finding a value in the TON DHT network.
/// </summary>
public readonly struct FindValueParams
{
    /// <summary>
    /// <para>The width of search.</para>
    /// <para><see cref="DhtConfigGlobal.DefaultK"/> will be used by default.</para>
    /// </summary>
    /// <inheritdoc cref="DhtConfigGlobal.ThrowIfKIsInvalid(int, string)" path="/exception"/>
    public int K
    {
        get => _k ?? DhtConfigGlobal.DefaultK;
        init
        {
            DhtConfigGlobal.ThrowIfKIsInvalid(value, nameof(K));

            _k = value;
        }
    }

    /// <summary>
    /// <para>The maximum number of concurrent requests.</para>
    /// <para><see cref="DhtConfigGlobal.DefaultA"/> will be used by default.</para>
    /// </summary>
    /// <inheritdoc cref="DhtConfigGlobal.ThrowIfAIsInvalid(int, string)" path="/exception"/>
    public int A
    {
        get => _a ?? DhtConfigGlobal.DefaultA;
        init
        {
            DhtConfigGlobal.ThrowIfAIsInvalid(value, nameof(A));

            _a = value;
        }
    }

    /// <summary>
    /// The index of a key.
    /// </summary>
    public int Index
    {
        get;
        init
        {
            if (value is < 0 or > DhtKey.MaxIndex)
                throw new ArgumentOutOfRangeException(nameof(Index), $"Must be between 0 and {DhtKey.MaxIndex}");

            field = value;
        }
    }

    /// <summary>
    /// If <see cref="bool">true</see>, <see cref="IDhtServer.DataBase"/> will be used to get and store a value;
    /// otherwise, if a value doesn't exist in the <see cref="IDhtServer.DataBase"/>
    /// or is specified as <see cref="bool">false</see>, a search will be initiated in TON DHT network.
    /// </summary>
    public bool UseDataBase { get; init; }

    /// <summary>
    /// <para>The time after which the process of searching the DHT value will be canceled.</para>
    /// <para>The default value is 10 seconds.</para>
    /// </summary>
    public TimeSpan Timeout
    {
        get => _timeout ?? DefaultTimeout;
        init => _timeout = value;
    }

    private readonly int? _k;
    private readonly int? _a;
    private readonly TimeSpan? _timeout;
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(10);
}