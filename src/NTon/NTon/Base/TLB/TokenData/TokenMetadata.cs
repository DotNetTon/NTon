using System.Collections.Frozen;
using System.Net;
using System.Net.Http.Json;
using System.Security.Authentication;
using System.Text;
using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Base.TLB.TokenData;

/// <summary>
/// A token metadata attributes.
/// </summary>
/// <seealso href="https://github.com/ton-blockchain/TEPs/blob/master/text/0064-token-data-standard.md#jetton-metadata-attributes"/>
public class TokenMetadata :
    Dictionary<string, string>,
    IDeserializableTLBSchema<TokenMetadata>,
    IEquatable<TokenMetadata>
{
    private const string NameKey = "name";
    private const string SymbolKey = "symbol";
    private const string DecimalsKey = "decimals";
    private const string ImageKey = "image";
    private const string DescriptionKey = "description";
    private const string UriKey = "uri";

    /// <summary>
    /// UTF8 string. The name of the token - e.g. "Example Coin".
    /// </summary>
    [JsonPropertyName(NameKey)]
    public string Name { get => this[NameKey]; init => this[NameKey] = value; }

    /// <summary>
    /// The symbol of the token - e.g. "XMPL".
    /// </summary>
    [JsonPropertyName(SymbolKey)]
    public string Symbol { get => this[SymbolKey]; init => this[SymbolKey] = value; }

    /// <summary>
    /// If not specified, 9 is used by default.
    /// UTF8 encoded string with number from 0 to 255.
    /// The number of decimals the token uses - e.g. 8, means to divide the token amount by 100000000 to get its user representation, while 0 means that tokens are indivisible: user representation of token number should correspond to token amount in wallet-contract storage.
    /// In case you specify decimals, it is highly recommended that you specify this parameter on-chain and that the smart contract code ensures that this parameter is immutable.
    /// </summary>
    [JsonPropertyName(DecimalsKey)]
    public string Decimals { get => this[DecimalsKey]; init => this[DecimalsKey] = value; }

    /// <summary>
    /// ASCII string. A URI pointing to a jetton icon with mime type image.
    /// </summary>
    [JsonPropertyName(ImageKey)]
    public string Image { get => this[ImageKey]; init => this[ImageKey] = value; }

    /// <summary>
    /// UTF8 string. Describes the token - e.g. "This is an example jetton for the TON network".
    /// </summary>
    [JsonPropertyName(DescriptionKey)]
    public string Description { get => this[DescriptionKey]; init => this[DescriptionKey] = value; }

    /// <summary>
    /// Used by "Semi-chain content layout".
    /// ASCII string. A URI pointing to JSON document with metadata.
    /// </summary>
    [JsonPropertyName(UriKey)]
    public string Uri { get => this[UriKey]; init => this[UriKey] = value; }

    private static readonly FrozenDictionary<string, Hash> KeyHashes = new Dictionary<string, Hash>
    {
        // sorted by hash
        { ImageKey, Hash.FromBase64("YQXWzHavQAMl6U1YjOURvlv9u3O0N9xR7KQ5F9ekPj0=") },
        { UriKey, Hash.FromBase64("cOXXtqKbOS+FB2/hXKLyBTxWwjOHKMTjPJ6N2x7oJ8w=") },
        { NameKey, Hash.FromBase64("gqNTf/Dbzn7sNdae3DoYnubxfYLzU6VT+aqWywvjzok=") },
        { SymbolKey, Hash.FromBase64("t2p8oVPCRnFlgzW70IlGNQ/8Yh+hxRbnEjCV1P/VxYE=") },
        { DescriptionKey, Hash.FromBase64("yQRvejetDqfO5zNVmE+lQomC+LN8j3vOyR96xxp80QQ=") },
        { DecimalsKey, Hash.FromBase64("7oD9Lx4DSA4igjY1lu51LXuyf1B3a5UIagJ5GJZ1kj4=") }
    }.ToFrozenDictionary();

    /// <summary>
    /// Initializes a new instance of the <see cref="TokenMetadata"/> class with empty parameters.
    /// </summary>
    public TokenMetadata()
    {
        foreach (string key in KeyHashes.Keys)
            TryAdd(key, string.Empty);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="TokenMetadata"/> class from data from the <see cref="CellSlice"/>.
    /// </summary>
    /// <param name="slice">The cell slice.</param>
    /// <exception cref="CellSliceException"/>
    public TokenMetadata(ref CellSlice slice) : this()
    {
        IFullContent fullContent = slice.Load<IFullContent>();

        if (fullContent is OnChain onChain)
        {
            foreach (KeyValuePair<string, Hash> row in KeyHashes)
            {
                if (
                    onChain.Data.TryGetValue(row.Value, out Ref<IContentData> value) &&
                    value.Value is SnakeContent snakeContent
                )
                {
                    this[row.Key] = snakeContent.Text;
                }
            }
        }
        else if (fullContent is OffChain offChain)
        {
            Uri = offChain.Uri;
        }
        else
        {
            throw new NotImplementedException();
        }
    }
    public int GetPayloadSize() => -1;
    public void Serialize(ref CellBuilder builder)
    {
        OnChain.HashMap data = [];

        foreach (KeyValuePair<string, string> row in this)
        {
            if (string.IsNullOrEmpty(row.Key) || string.IsNullOrEmpty(row.Value))
                continue;

            if (!KeyHashes.TryGetValue(row.Key, out Hash? keyHash))
                keyHash = Hash.FromSha256Hash(Encoding.ASCII.GetBytes(row.Key));

            data.Add(keyHash, new SnakeContent(row.Value));
        }

        builder.StoreSchema(new OnChain
        {
            Data = data
        });
    }
    public Cell ToCell(bool useSourceCell = true) => Cell.FromSchema(this);
    public Hash GetHash(bool useSourceCell = true) => ToCell(useSourceCell).GetHash();
    public async Task LoadFromUri(CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(Uri))
            throw new InvalidOperationException($"{nameof(Uri)} isn't set for this content.");

        Uri uri = new(Uri);

        if (uri.Scheme.Equals("ipfs", StringComparison.OrdinalIgnoreCase))
            uri = new($"https://ipfs.io/ipfs/{Uri[7..]}"); // remove "ipfs://"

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
        using HttpResponseMessage response = await client.GetAsync(uri, cancellationToken).ConfigureAwait(false);
        response.EnsureSuccessStatusCode();

        Dictionary<string, object>? content = await response.Content.ReadFromJsonAsync<Dictionary<string, object>>(
            cancellationToken
        ).ConfigureAwait(false);

        if (content != null)
        {
            foreach (KeyValuePair<string, object> kvp in content)
            {
                if (
                    TryGetValue(kvp.Key, out string? existsValue) &&
                    string.IsNullOrEmpty(existsValue) &&
                    kvp.Value is string newValue
                )
                {
                    this[kvp.Key] = newValue;
                }
            }
        }
    }
    public override int GetHashCode() => base.GetHashCode();
    public override bool Equals(object? obj) => Equals(obj as TokenMetadata);
    public bool Equals(TokenMetadata? other)
    {
        if (other is null)
            return false;

        return other.Count == Count && !other.Except(this).Any();
    }
    public static TokenMetadata Deserialize(ref CellSlice slice) => new(ref slice);
    public static async Task<TokenMetadata> LoadFromUri(string uri, CancellationToken cancellationToken = default)
    {
        TokenMetadata jettonContent = new() { Uri = uri };

        await jettonContent.LoadFromUri(cancellationToken).ConfigureAwait(false);

        return jettonContent;
    }
}