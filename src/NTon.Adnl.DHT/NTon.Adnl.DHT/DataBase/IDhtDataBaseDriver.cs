using NTon.Adnl.DHT.TL;

namespace NTon.Adnl.DHT;

/// <summary>
/// Exposes a storage driver for a DHT database.
/// </summary>
public interface IDhtDataBaseDriver : IDisposable
{
    /// <summary>
    /// Adds a DHT value to a driver storage.
    /// </summary>
    /// <param name="value">The DHT database value.</param>
    void AddValue(DhtValue value);

    /// <summary>
    /// Updates a DHT value in a driver storage.
    /// </summary>
    /// <param name="existValue">The existing DHT database value.</param>
    /// <param name="newValue">The new DHT database value.</param>
    void UpdateValue(DhtValue existValue, DhtValue newValue);

    /// <summary>
    /// Removes a DHT value from a driver storage.
    /// </summary>
    /// <param name="value">The DHT database value.</param>
    void RemoveValue(DhtValue value);

    /// <summary>
    /// Saves DHT database values to a driver storage.
    /// </summary>
    /// <param name="values">The DHT database values.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task SaveAll(ICollection<DhtValue> values, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads DHT database values from a driver storage.
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the DHT database values.</returns>
    Task<IReadOnlyCollection<DhtValue>> LoadAll(CancellationToken cancellationToken = default);
}