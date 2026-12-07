using System.Reflection;
using NTon;
using NTon.DNS.TLB;
using NTon.TLB;
using NTon.TonNode.TLB.Blocks;

TLBSchemaMap.LoadSchemas(typeof(Hash));
TLBSchemaMap.LoadSchemas(typeof(DnsAdnlAddress));
TLBSchemaMap.LoadSchemas(typeof(BlockDescription));

Console.WriteLine("----------------------------------------------------------------------------------------------");
Console.ForegroundColor = ConsoleColor.Red;
Console.WriteLine("Red line - TLB schema exists in the 'block.tlb' file but is not implemented in 'NTon'.");
Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("Yellow line - TLB schema is implemented in 'NTon' but does not exist in the 'block.tlb' file.");
Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Green line - TLB schema is implemented in 'NTon' and exist in the 'block.tlb' file.");
Console.ResetColor();
Console.WriteLine("----------------------------------------------------------------------------------------------");
Console.WriteLine();

string url = "https://raw.githubusercontent.com/ton-blockchain/ton/refs/heads/master/crypto/block/block.tlb";

using HttpClient httpClient = new();
string data = await httpClient.GetStringAsync(url).ConfigureAwait(false);

HashSet<string> originSchemas = ParseOriginSchemas(data);
HashSet<string> existSchemas = ParseExistSchemas();

foreach (string originSchema in originSchemas)
{
    if (!existSchemas.Contains(originSchema))
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(originSchema);
        Console.ResetColor();
    }
}

foreach (string existSchema in existSchemas)
{
    if (!originSchemas.Contains(existSchema))
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(existSchema);
        Console.ResetColor();
    }
}

foreach (string existSchema in existSchemas)
{
    if (originSchemas.Contains(existSchema))
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(existSchema);
        Console.ResetColor();
    }
}

static HashSet<string> ParseOriginSchemas(string input)
{
    string[] lines = input.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries);
    HashSet<string> schemas = [];
    List<string> currentSchema = [];
    bool inMultilineComment = false;

    foreach (string line in lines)
    {
        string trimmed = line.Trim();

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
            schema = TLBSchemaAttribute.FilterSchema(ref schema);

            schemas.Add(schema);
            currentSchema.Clear();
        }
    }

    return schemas;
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
            IEnumerable<TLBSchemaAttribute> attributes = type.GetCustomAttributes<TLBSchemaAttribute>();

            foreach (TLBSchemaAttribute attribute in attributes)
                existSchemas.Add(attribute.Schema);
        }
    }

    return existSchemas;
}