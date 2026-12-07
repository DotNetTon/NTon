using System.Collections.Frozen;
using System.Net;
using System.Security.Authentication;
using System.Text.Json;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.TL;
using NTon.TonNode.TL;

namespace NTon.Adnl.Config;

/// <summary>
/// Represents a global network configuration of the TON blockchain.
/// <para>
/// This class contains the static list of default configurations that are stored on <see href="https://ton.org/"/>.
/// To get access to it, use method <see cref="Get"/> and then load from file or URL, if not loaded before.
/// </para>
/// </summary>
public class NetworkConfig
{
    /// <summary>
    /// The folder path to saving configuration files.
    /// </summary>
    public string ConfigFolder { get; set; } = $"{AppDomain.CurrentDomain.BaseDirectory}config";

    /// <summary>
    /// The LiteServer's address list.
    /// </summary>
    public IReadOnlyList<LiteServerAddress> LiteServers { get; private set; } = [];

    /// <summary>
    /// The DHT global configuration.
    /// </summary>
    public DhtConfigGlobal Dht { get; private set; } = new();

    /// <summary>
    /// The validator configuration.
    /// </summary>
    public ValidatorConfigGlobal ValidatorConfig { get; private set; } = new()
    {
        ZeroState = new(),
        InitBlock = new()
    };

    /// <summary>
    /// The network type of this configuration.
    /// </summary>
    public NetworkType NetworkType { get; }

    /// <summary>
    /// The <see cref="Uri"/> of this configuration file.
    /// </summary>
    public Uri ConfigUrl { get; }

    /// <summary>
    /// The name of the saved configuration file.
    /// </summary>
    public string FileName { get; }

    /// <summary>
    /// The list of default configurations.
    /// </summary>
    private static readonly FrozenDictionary<NetworkType, NetworkConfig> Instances;

    /// <summary>
    /// Initializes the default configurations list.
    /// </summary>
    static NetworkConfig()
    {
        Dictionary<NetworkType, string> urls = new()
        {
            { NetworkType.Main, "https://ton.org/global-config.json" },
            { NetworkType.Test, "https://ton.org/testnet-global.config.json" }
        };

        Instances = urls.Select(x =>
            new KeyValuePair<NetworkType, NetworkConfig>(x.Key, new NetworkConfig(x.Key, x.Value))
        ).ToFrozenDictionary();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="NetworkConfig"/> class.
    /// </summary>
    /// <param name="type">The type of network.</param>
    /// <param name="configUrl">The URL of the configuration file.</param>
    /// <param name="fileName">The name of the saved configuration file. If null, the name of the file will be gotten from the <paramref name="configUrl"/>.</param>
    /// <exception cref="UriFormatException"/>
    /// <exception cref="ArgumentException"/>
    /// <exception cref="ArgumentNullException"/>
    public NetworkConfig(NetworkType type, string configUrl, string? fileName = null)
    {
        NetworkType = type;
        ConfigUrl = new(configUrl);
        FileName = string.IsNullOrEmpty(fileName)
            ? Path.GetFileName(configUrl)
            : fileName;

        if (string.IsNullOrEmpty(FileName))
        {
            throw new ArgumentException(
                $"The config URL doesn't contain a file name." +
                $"Please, specify it in the constructor param '{nameof(fileName)}'",
                nameof(configUrl)
            );
        }
    }

    /// <summary>
    /// Returns a global network configuration for a specified network.
    /// </summary>
    /// <param name="type">The type of network.</param>
    /// <returns>The global network configuration.</returns>
    /// <exception cref="ArgumentException"/>
    public static NetworkConfig Get(NetworkType type)
    {
        return Instances.TryGetValue(type, out NetworkConfig? config)
            ? config
            : throw new ArgumentException($"Configuration for network '{type}' does not exist.");
    }

    /// <summary>
    /// Loads the configuration data from URL.
    /// <para>
    /// Loaded configuration data can be saved to a file.
    /// Saved file name will equal the file name in <see cref="ConfigUrl"/>.
    /// If a configuration file already exists, it will be overridden.
    /// </para>
    /// </summary>
    /// <param name="saveToFile">Indicates that save loaded configuration to file or not.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="HttpRequestException"/>
    /// <exception cref="TaskCanceledException"/>
    /// <exception cref="JsonException"/>
    /// <exception cref="InvalidOperationException"/>
    public async Task LoadFromUrlAsync(bool saveToFile = true, CancellationToken cancellationToken = default)
    {
        using HttpClient client = new(new HttpClientHandler
        {
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            SslProtocols = SslProtocols.Tls12 | SslProtocols.Tls13,
            UseCookies = false,
            AllowAutoRedirect = false
        })
        {
            Timeout = TimeSpan.FromSeconds(5),
        };
        using HttpResponseMessage response = await client.GetAsync(ConfigUrl, cancellationToken).ConfigureAwait(false);

        byte[] json = await response
            .EnsureSuccessStatusCode()
            .Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);

        if (saveToFile)
            await File.WriteAllBytesAsync(GetFilePath(), json, cancellationToken).ConfigureAwait(false);

        ApplyData(JsonSerializer.Deserialize<ConfigData>(json));
    }

    /// <summary>
    /// Tries to load the configuration data from a file.
    /// <para>The file path will be created from <see cref="ConfigFolder"/> and the file name in <see cref="ConfigUrl"/>.</para>
    /// </summary>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <param name="fileLifeTime">The file lifetime. If the file was edited more than this time ago, it will not be read.</param>
    /// <returns>A task that represents the asynchronous operation. The result of its task contains the value that indicates a file exists.</returns>
    /// <exception cref="InvalidOperationException"/>
    /// <exception cref="JsonException"/>
    public async Task<bool> TryLoadFromFileAsync(TimeSpan? fileLifeTime = null, CancellationToken cancellationToken = default)
    {
        string filePath = GetFilePath();

        if (File.Exists(filePath))
        {
            DateTime lastAccess = File.GetLastAccessTimeUtc(filePath);

            if (!fileLifeTime.HasValue || DateTime.UtcNow - lastAccess < fileLifeTime)
            {
                byte[] json = await File.ReadAllBytesAsync(filePath, cancellationToken).ConfigureAwait(false);
                ConfigData config = JsonSerializer.Deserialize<ConfigData>(json);

                ApplyData(config);

                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Loads the configuration data from a file.
    /// <para>The file path will be created from <see cref="ConfigFolder"/> and the file name in <see cref="ConfigUrl"/>.</para>
    /// </summary>
    /// <param name="fileLifeTime">The file lifetime. If the file was edited more than this time ago, it will not be read.</param>
    /// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    /// <exception cref="FileNotFoundException"/>
    /// <exception cref="InvalidOperationException"/>
    /// <exception cref="JsonException"/>
    public async Task LoadFromFileAsync(TimeSpan? fileLifeTime = null, CancellationToken cancellationToken = default)
    {
        if (!await TryLoadFromFileAsync(fileLifeTime, cancellationToken).ConfigureAwait(false))
            throw new FileNotFoundException("Configuration file not exists or expired.", GetFilePath());
    }

    /// <summary>
    /// Returns a path to a configuration file.
    /// </summary>
    /// <returns>A path to a configuration file.</returns>
    public string GetFilePath()
    {
        if (string.IsNullOrEmpty(ConfigFolder))
            return FileName;

        if (!Directory.Exists(ConfigFolder))
            Directory.CreateDirectory(ConfigFolder);

        return $"{ConfigFolder}{Path.DirectorySeparatorChar}{FileName}";
    }

    /// <summary>
    /// Apply new configuration data to this object.
    /// </summary>
    /// <param name="config">The new configuration data.</param>
    private void ApplyData(ConfigData config)
    {
        if (config.LiteServers is not null)
            LiteServers = config.LiteServers.AsReadOnly();

        if (config.Dht is not null)
            Dht = config.Dht;

        if (config.Validator is not null)
            ValidatorConfig = config.Validator;
    }
}