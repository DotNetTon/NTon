using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT;

/// <summary>
/// Represents a database of DHT values.
/// </summary>
public class DhtDataBase : IDisposable
{
    /// <summary>
    /// The list of the stored values.
    /// </summary>
    public ICollection<DhtValue> Values => _values.Values;

    /// <summary>
    /// The storage driver of this DHT database.
    /// </summary>
    public IDhtDataBaseDriver? Driver { get; set; }

    /// <summary>
    /// <para>Changes the interval between <see cref="RemoveExpired()"/> invocations for the timer.
    /// Specify <see cref="Timeout.InfiniteTimeSpan"/> to prevent invocations for the timer.</para>
    /// <para>The timer is disabled by default.</para>
    /// </summary>
    /// <exception cref="InvalidOperationException"/>
    /// <inheritdoc cref="Timer.Change(TimeSpan, TimeSpan)" path="/exception"/>
    public TimeSpan CleanupInterval
    {
        get;
        set
        {
            if (!_timer.Change(value, value))
                throw new InvalidOperationException("Cleanup timer is not updated.");

            field = value;
        }
    } = Timeout.InfiniteTimeSpan;

    private readonly ConcurrentDictionary<Hash, DhtValue> _values = [];
    private readonly Timer _timer;
    private bool _isDisposed;
    public DhtDataBase()
    {
        _timer = new(_ => RemoveExpired(), null, Timeout.Infinite, Timeout.Infinite);
    }

    /// <summary>
    /// Stores a DHT value to database.
    /// </summary>
    /// <param name="value">The DHT value.</param>
    /// <param name="checkValue">If <see cref="bool">true</see>, the DHT value will be checked for correctness of parameters and <see cref="IDhtUpdateRule">update rule</see>.</param>
    /// <returns><see cref="bool">true</see> if DHT value is stored; otherwise <see cref="bool">false</see>.</returns>
    public bool Store(DhtValue value, bool checkValue = true)
    {
        DhtKeyDescription keyDescription = value.KeyDescription;

        if (checkValue)
        {
            if (!value.Check() || !keyDescription.UpdateRule.CheckValue(ref value))
                return false;
        }

        _values.AddOrUpdate(keyDescription.Key.GetHash(), AddFactory, UpdateFactory, value);

        return true;
    }
    private DhtValue AddFactory(Hash _, DhtValue newValue)
    {
        Driver?.AddValue(newValue);

        return newValue;
    }
    private DhtValue UpdateFactory(Hash _, DhtValue existValue, DhtValue newValue)
    {
        if (existValue.Equals(newValue))
            return existValue;

        IDhtUpdateRule existUpdateRule = existValue.KeyDescription.UpdateRule;

        if (
            existUpdateRule.Equals(newValue.KeyDescription.UpdateRule) &&
            existUpdateRule.UpdateValue(existValue, ref newValue)
        )
        {
            Driver?.UpdateValue(existValue, newValue);

            return newValue;
        }

        return existValue;
    }

    /// <summary>
    /// Tries to get a DHT value by the <see cref="DhtKey">DHT value's key</see> from the database.
    /// </summary>
    /// <param name="key">The DHT value's key.</param>
    /// <inheritdoc cref="TryGetValue(Hash, out DhtValue?)"/>
    public bool TryGetValue(DhtKey key, [NotNullWhen(true)] out DhtValue? value)
        => TryGetValue(key.GetHash(), out value);

    /// <summary>
    /// Tries to get a DHT value by the hash of a <see cref="DhtKey">DHT value's key</see> from the database.
    /// </summary>
    /// <remarks>If the value exists in the database, but it's expired, it will be removed from the database.</remarks>
    /// <param name="key">The hash of a <see cref="DhtKey">DHT value's key</see>.</param>
    /// <param name="value">The DHT value.</param>
    /// <returns><see cref="bool">true</see> if <paramref name="value"/> is exist in database and it's not expired; otherwise, <see cref="bool">false</see>.</returns>
    public bool TryGetValue(Hash key, [NotNullWhen(true)] out DhtValue? value)
    {
        if (_values.TryGetValue(key, out value))
        {
            if (!value.IsExpired)
                return true;

            RemoveValue(key, out _);
        }

        value = null;

        return false;
    }

    /// <summary>
    /// Tries to remove a DHT value by the <see cref="DhtKey">DHT value's key</see> from the database.
    /// </summary>
    /// <inheritdoc cref="RemoveValue(Hash, out DhtValue?)"/>
    public bool RemoveValue(DhtKey key, [NotNullWhen(true)] out DhtValue? value)
        => RemoveValue(key.GetHash(), out value);

    /// <summary>
    /// Tries to remove a DHT value by the hash of a <see cref="DhtKey">DHT value's key</see> from the database.
    /// </summary>
    /// <param name="key">The hash of a <see cref="DhtKey">DHT value's key</see>.</param>
    /// <param name="value">The DHT value.</param>
    /// <returns><see cref="bool">true</see> if <paramref name="value"/> is exist in database and it's was removed; otherwise, <see cref="bool">false</see>.</returns>
    public bool RemoveValue(Hash key, [NotNullWhen(true)] out DhtValue? value)
    {
        if (!_values.TryRemove(key, out value))
            return false;

        Driver?.RemoveValue(value);

        return true;
    }

    /// <summary>
    /// Saves the database in the storage provided by the <see cref="Driver"/>.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="Exception"/>
    public Task SaveToStorage(CancellationToken cancellationToken = default)
    {
        if (Driver is null)
        {
            throw new InvalidOperationException(
                $"Need to set up a database driver in the property '{Driver}' before this operation."
            );
        }

        return !_values.IsEmpty ? Driver.SaveAll(_values.Values, cancellationToken) : Task.CompletedTask;
    }

    /// <summary>
    /// Loads the database from the storage provided by the <see cref="Driver"/>.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task LoadFromStorage(CancellationToken cancellationToken = default)
    {
        if (Driver is null)
        {
            throw new InvalidOperationException(
                $"Need to set up a database driver in the property '{Driver}' before this operation."
            );
        }

        IReadOnlyCollection<DhtValue> values = await Driver.LoadAll(cancellationToken).ConfigureAwait(false);
        _values.Clear();

        foreach (DhtValue value in values)
        {
            if (!value.IsExpired)
                _values.TryAdd(value.KeyDescription.Key.GetHash(), value);
        }
    }

    /// <summary>
    /// <para>Removes all expired DHT values from <see cref="Values"/>.</para>
    /// <para>Can be started automatically by setting the <see cref="CleanupInterval"/> property.</para>
    /// </summary>
    public void RemoveExpired()
    {
        int now = (int)DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        foreach (DhtValue value in _values.Values)
        {
            if (value.TTL >= now)
                continue;

            Hash keyHash = value.KeyDescription.Key.GetHash();
            _values.TryRemove(keyHash, out _);
        }
    }
    public void Dispose()
    {
        if (!_isDisposed)
        {
            _isDisposed = true;
            _timer.Dispose();
            Driver?.Dispose();
        }

        GC.SuppressFinalize(this);
    }
}