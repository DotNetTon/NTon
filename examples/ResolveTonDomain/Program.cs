using NTon;
using NTon.DNS;
using NTon.DNS.TLB;
using NTon.TonClient.TonCenter.V2;
using NTon.Utils;

string domainName = "foundation.ton";
TonCenterClient tonClient = new(NetworkType.Main, "provide API key");

Console.WriteLine($"Initializing {nameof(TonDnsResolver)}");

TonDnsResolver resolver = await TonDnsResolver.InitRootResolver(tonClient);

Console.WriteLine("Resolving all DNS records");

IReadOnlyDictionary<DnsRecordType, IDnsRecord> records = await resolver.ResolveAll(domainName);

foreach (KeyValuePair<DnsRecordType, IDnsRecord> record in records)
{
    Console.Write($"{record.Key}: ");
    Console.WriteLine(record.Value switch
    {
        DnsSmcAddress smc => smc.SmcAddress.ToString(AddressFormat.Friendly),
        DnsNextResolver next => next.Resolver.ToString(AddressFormat.Friendly),
        DnsStorageAddress storage => storage.BagId.ToString(BytesEncoding.Base64),
        DnsAdnlAddress adnl => adnl.AdnlAddress.ToString(BytesEncoding.Base64)
    });
}
    
Console.WriteLine();
Console.WriteLine("Resolving smart contract address");

DnsSmcAddress smcAddress = await resolver.Resolve<DnsSmcAddress>(domainName);

Console.WriteLine($"Address: {smcAddress.SmcAddress.ToString(AddressFormat.Friendly)}");
Console.WriteLine("To stop the app, press any key.");
Console.WriteLine();
Console.ReadKey();