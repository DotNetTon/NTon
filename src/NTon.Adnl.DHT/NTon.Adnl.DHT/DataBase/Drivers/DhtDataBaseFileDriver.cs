using NTon.Adnl.DHT.TL;
using NTon.Logging;
using NTon.TL;
using NTon.Utils;

namespace NTon.Adnl.DHT;

/// <summary>
/// Represents a file storage driver for a DHT database.
/// </summary>
/// <param name="filePath">The file path.</param>
public class DhtDataBaseFileDriver(
    DhtDataBase dataBase,
    string filePath,
    ILoggerFactory? loggerFactory = null
) : IDhtDataBaseDriver
{
    private readonly ILogger? _logger = loggerFactory?.CreateLogger(nameof(DhtDataBaseFileDriver));
    private readonly AsyncLock _asyncLock = new();
    private bool _isDisposed;
    public void AddValue(DhtValue value)
    {
#if DEBUG
        _logger?.Debug($"Add value '{value.KeyDescription.Key.GetHash().ToString(BytesEncoding.Base64)}'");
#endif

        SaveAllAsync();
    }
    public void UpdateValue(DhtValue existValue, DhtValue newValue)
    {
#if DEBUG
        _logger?.Debug($"Update value '{existValue.KeyDescription.Key.GetHash().ToString(BytesEncoding.Base64)}'");
#endif

        SaveAllAsync();
    }
    public void RemoveValue(DhtValue value)
    {
#if DEBUG
        _logger?.Debug($"Remove value '{value.KeyDescription.Key.GetHash().ToString(BytesEncoding.Base64)}'");
#endif

        SaveAllAsync();
    }
    private async void SaveAllAsync()
    {
        try
        {
            await SaveAll(dataBase.Values).ConfigureAwait(false);
        }
        catch { /* ignore */ }
    }
    public async Task SaveAll(ICollection<DhtValue> values, CancellationToken cancellationToken = default)
    {
        using (await _asyncLock.LockAsync().ConfigureAwait(false))
        {
            DataBaseValues valuesToSerialize = new([.. values]);

            await File.WriteAllBytesAsync(
                filePath,
                valuesToSerialize.ToBytes(),
                cancellationToken
            ).ConfigureAwait(false);
        }
    }
    public async Task<IReadOnlyCollection<DhtValue>> LoadAll(CancellationToken cancellationToken = default)
    {
        using (await _asyncLock.LockAsync().ConfigureAwait(false))
        {
            if (File.Exists(filePath))
            {
                try
                {
                    byte[] data = await File.ReadAllBytesAsync(filePath, cancellationToken).ConfigureAwait(false);
                    DataBaseValues values = new(data);

                    return values.Values.AsReadOnly();
                }
                catch
                {
                    _logger?.Info($"DHT database file '{filePath}' corrupted.");
                }
            }

            return [];
        }
    }
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    protected virtual void Dispose(bool disposing)
    {
        if (!_isDisposed)
            _isDisposed = true;
    }
    private record DataBaseValues
    {
        public DhtValue[] Values { get; }
        public DataBaseValues(DhtValue[] values) => Values = values;
        public DataBaseValues(byte[] data)
        {
            TLReader reader = new(data);
            Values = reader.ReadSchemas<DhtValue>();
            reader.EndRead();
        }
        public byte[] ToBytes()
        {
            int payloadSize = ITLSchema.GetPayloadSize(Values, false);
            byte[] data = new byte[payloadSize];
            TLWriter writer = new(data);
            writer.WriteSchemas(Values, false);
            writer.EndWrite();

            return data;
        }
    }
}