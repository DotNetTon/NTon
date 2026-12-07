using System.Text;
using System.Web;

namespace NTon.TonClient.TonConsole;

public static class HttpExtensions
{
    public const string HeaderAcceptLanguage = "Accept-Language";
    public static string HttpEscape(this string value) => HttpUtility.UrlEncode(value);
    public static string ToHttpString(this bool value) => value ? "true" : "false";
    public static string ToHttpString(this IEnumerable<string> values) => string.Join(',', values);
    public static string ToUrlParams(this UriQueryParams? values, in string baseUrl)
    {
        if (values is not null && values.Count > 0)
        {
            StringBuilder urlBuilder = new();
            urlBuilder.Append(baseUrl);
            urlBuilder.Append(baseUrl.Contains('?') ? "&" : "?");

            foreach (KeyValuePair<string, string> kvp in values)
                urlBuilder.Append(kvp.Key.HttpEscape() + "=" + kvp.Value.HttpEscape() + "&");

            urlBuilder.Remove(urlBuilder.Length - 1, 1);

            return urlBuilder.ToString();
        }

        return baseUrl;
    }
}