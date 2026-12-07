namespace NTon.TonClient.TonConsole;

public class UriQueryParams : List<KeyValuePair<string, string>>
{
    public UriQueryParams() { }
    public UriQueryParams(int capacity) : base(capacity) { }
    public UriQueryParams(IEnumerable<KeyValuePair<string, string>> collection) : base(collection) { }
    public void Add(string key, string value) => Add(new KeyValuePair<string, string>(key, value));
}