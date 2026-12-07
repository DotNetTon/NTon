using System.Reflection;
using NTon;
using NTon.Adnl.DHT.TL;
using NTon.Adnl.Http.TL;
using NTon.Adnl.Overlay.TL;
using NTon.Adnl.RLDP.TL;
using NTon.Adnl.TL;
using NTon.TL;
using NTon.TonClient.LiteClient.TL;
using NTon.TonNode.TL;
using NTon.Utils;

TLSchemaMap.LoadSchemas(typeof(Hash));
TLSchemaMap.LoadSchemas(typeof(IAdnlAddress));
TLSchemaMap.LoadSchemas(typeof(DhtValue));
TLSchemaMap.LoadSchemas(typeof(HttpRequest));
TLSchemaMap.LoadSchemas(typeof(OverlayQuery));
TLSchemaMap.LoadSchemas(typeof(RldpMessage));
TLSchemaMap.LoadSchemas(typeof(GetMasterchainInfo));
TLSchemaMap.LoadSchemas(typeof(TonNodeData));

Console.WriteLine("----------------------------------------------------------------------------------------------------------------");
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("Red line - TL schema exists in the 'ton_api.tl' or 'lite_api.tl' files but is not implemented in 'NTon'.");
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("Yellow line - TL schema is implemented in 'NTon' but does not exist in the 'ton_api.tl' or 'lite_api.tl' files.");
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Green line - TL schema is implemented in 'NTon' and exist in the 'ton_api.tl' or 'lite_api.tl' files.");
Console.ResetColor();
Console.WriteLine("----------------------------------------------------------------------------------------------------------------");
Console.WriteLine();

string url1 = "https://raw.githubusercontent.com/ton-blockchain/ton/refs/heads/master/tl/generate/scheme/ton_api.tl";
string url2 = "https://raw.githubusercontent.com/ton-blockchain/ton/refs/heads/master/tl/generate/scheme/lite_api.tl";

using HttpClient httpClient = new();
string data1 = await httpClient.GetStringAsync(url1).ConfigureAwait(false);
string data2 = await httpClient.GetStringAsync(url2).ConfigureAwait(false);

HashSet<string> originSchemas = [];
HashSet<string> existSchemas = ParseExistSchemas();

ParseOriginSchemas(originSchemas, data1);
ParseOriginSchemas(originSchemas, data2);

foreach (string originSchema in originSchemas)
{
    string schema = originSchema;
    
    if (!existSchemas.Contains(schema))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"0x{TLSchemaAttribute.CalculateOpCode(ref schema).ToHex()} {schema}");
        Console.ResetColor();
    }
}

foreach (string existSchema in existSchemas)
{
    string schema = existSchema;
    
    if (!originSchemas.Contains(existSchema))
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"0x{TLSchemaAttribute.CalculateOpCode(ref schema).ToHex()} {schema}");
        Console.ResetColor();
    }
}

foreach (string existSchema in existSchemas)
{
    string schema = existSchema;
    
    if (originSchemas.Contains(existSchema))
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"0x{TLSchemaAttribute.CalculateOpCode(ref schema).ToHex()} {schema}");
        Console.ResetColor();
    }
}
static void ParseOriginSchemas(HashSet<string> schemas, string input)
{
    string[] lines = input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
    List<string> currentSchema = [];
    bool inMultilineComment = false;

    foreach (string line in lines)
    {
        string trimmed = line.Trim();

        if (trimmed is "---functions---" or "---types---")
            continue;

        if (trimmed.StartsWith("/*"))
        {
            inMultilineComment = true;
            continue;
        }

        if (trimmed.Contains("*/"))
        {
            inMultilineComment = false;
            continue;
        }

        if (inMultilineComment)
            continue;

        int commentIndex = trimmed.IndexOf("//", StringComparison.Ordinal);

        if (commentIndex >= 0)
            trimmed = trimmed[..commentIndex].Trim();

        if (string.IsNullOrWhiteSpace(trimmed))
            continue;

        currentSchema.Add(trimmed);

        if (trimmed.EndsWith(';'))
        {
            string schema = string.Join(" ", currentSchema);
            schema = TLSchemaAttribute.FilterSchema(ref schema);

            schemas.Add(schema);
            currentSchema.Clear();
        }
    }
}
static HashSet<string> ParseExistSchemas()
{
    HashSet<string> existSchemas = [];

    foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
    {
        string name = assembly.GetName().Name ?? string.Empty;

        if (!name.StartsWith("NTon"))
            continue;

        Type[] allTypes = assembly.GetTypes();

        for (int i = 0; i < allTypes.Length; i++)
        {
            Type type = allTypes[i];
            IEnumerable<TLSchemaAttribute> attributes = type.GetCustomAttributes<TLSchemaAttribute>();

            foreach (TLSchemaAttribute attribute in attributes)
                existSchemas.Add(attribute.Schema);
        }
    }

    return existSchemas;
}