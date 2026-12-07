using Moq;
using Moq.Language;
using NTon.Base.TLB.Messages;
using NTon.Base.TLB.Stack;
using NTon.DNS.TLB;
using NTon.TLB;
using NTon.TonClient;

namespace NTon.DNS.Tests;

public class DnsRecordResolverTest
{
    private const string TestDomain = "foundation.ton";
    private static readonly Address Root = Address.FromString("Ef_lZ1T4NCb2mwkme9h2rJfESCE0W34ma9lWp7-_uY3zXDvq");
    private static readonly MsgAddressStd Next = new(Address.FromString("EQC3dNlesgVD8YbAazcauIrXBPfiVhMMr5YYk2in0Mtsz0Bz"));
    private readonly Mock<ITonClient> _client = new();
    private readonly TonDnsResolver _resolverContract;
    public DnsRecordResolverTest()
    {
        _resolverContract = new(_client.Object, Root);
    }

    [Fact]
    public async Task ResolveAll()
    {
        DnsRecordSet allEntries = new()
        {
            { DnsStorageAddress.RecordTypeHash, new DnsStorageAddress { BagId = Hash.CreateRandom() } },
            { DnsSmcAddress.RecordTypeHash, new DnsSmcAddress { SmcAddress = new MsgAddressStd(Address.CreateRandom()) } },
            { DnsAdnlAddress.RecordTypeHash, new DnsAdnlAddress { AdnlAddress = Hash.CreateRandom() } },
        };

        CreateNextResolverSetup()
            .ReturnsAsync([
                new VmValueCell(allEntries.ToCell()),
                new VmValueTinyInt(96)
            ]);

        await DnsRecordResolver.ResolveAll(_resolverContract, TestDomain, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task NextResolver()
    {
        CreateNextResolverSetup();

        DnsNextResolver nextResolver = await DnsRecordResolver.Resolve<DnsNextResolver>(
            _resolverContract,
            TestDomain,
            TestContext.Current.CancellationToken
        );

        Assert.NotNull(nextResolver);
        Assert.True(Next.AddressEquals(nextResolver.Resolver));
        VerifyResolve(Root, 0, DnsNextResolver.RecordTypeStackValue);
        _client.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Wallet()
    {
        Address expectedValue = Address.CreateRandom();
        DnsSmcAddress dnsSmcAddress = await ResolveEntry(new DnsSmcAddress
        {
            SmcAddress = new MsgAddressStd(expectedValue)
        });

        Assert.True(dnsSmcAddress.SmcAddress.AddressEquals(expectedValue));
    }

    [Fact]
    public async Task Site()
    {
        Hash expectedValue = Hash.CreateRandom();
        DnsAdnlAddress adnlAddress = await ResolveEntry(new DnsAdnlAddress
        {
            AdnlAddress = expectedValue
        });

        Assert.Equal(expectedValue, adnlAddress.AdnlAddress);
    }

    [Fact]
    public async Task Storage()
    {
        Hash expectedValue = Hash.CreateRandom();
        DnsStorageAddress storageAddress = await ResolveEntry(new DnsStorageAddress
        {
            BagId = expectedValue
        });

        Assert.Equal(expectedValue, storageAddress.BagId);
    }

    [Fact]
    public async Task NoEntry()
    {
        CreateNextResolverSetup()
            .ReturnsAsync([
                new VmValueNull(),
                VmValueTinyInt.Zero
            ]);

        TonDnsException ex = await Assert.ThrowsAsync<TonDnsException>(
            () => DnsRecordResolver.Resolve<DnsSmcAddress>(
                _resolverContract,
                TestDomain,
                TestContext.Current.CancellationToken
            )
        );
        Assert.Equal(
            $"The domain '{TestDomain}' doesn't have a DNS record with type {DnsRecordType.Wallet}.",
            ex.Message
        );
    }

    [Fact]
    public async Task InvalidResponse()
    {
        CreateNextResolverSetup().ReturnsAsync([]);

        TonDnsException ex = await Assert.ThrowsAsync<TonDnsException>(
            () => DnsRecordResolver.Resolve<DnsSmcAddress>(
                _resolverContract,
                TestDomain,
                TestContext.Current.CancellationToken
            )
        );
        Assert.Equal("Failed to resolve the domain. The TON client returned an invalid answer.", ex.Message);
    }

    [Fact]
    public async Task MismatchSchema()
    {
        CreateNextResolverSetup()
            .ReturnsAsync([
                new VmValueCell(new DnsStorageAddress().ToCell()),
                new VmValueTinyInt(96)
            ]);

        CellSliceException ex = await Assert.ThrowsAsync<CellSliceException>(
            () => DnsRecordResolver.Resolve<DnsSmcAddress>(
                _resolverContract,
                TestDomain,
                TestContext.Current.CancellationToken
            )
        );
        Assert.Equal($"Invalid prefix: 0x9FD3 expected, actual 0x7473.", ex.Message);
    }
    private async Task<T> ResolveEntry<T>(T dnsEntrySchema)
        where T : ITypedDnsRecord<T>
    {
        CreateNextResolverSetup()
            .ReturnsAsync([
                new VmValueCell(dnsEntrySchema.ToCell()),
                new VmValueTinyInt(96)
            ]);

        T entrySchema = await DnsRecordResolver.Resolve<T>(_resolverContract, TestDomain);

        Assert.NotNull(entrySchema);
        VerifyResolve(Root, 0, T.RecordTypeStackValue);
        VerifyResolve(Next, 24, T.RecordTypeStackValue);
        _client.VerifyNoOtherCalls();

        return entrySchema;
    }
    private ISetupSequentialResult<Task<VmStack>> CreateNextResolverSetup()
    {
        return _client
            .SetupSequence(x => x.RunSmcMethod(
                It.IsAny<IAddress>(),
                It.IsAny<string>(),
                It.IsAny<VmStack?>(),
                It.IsAny<CancellationToken>()
            ))
            .ReturnsAsync([
                new VmValueCell(new DnsNextResolver
                {
                    Resolver = Next
                }.ToCell()),
                new VmValueTinyInt(24)
            ]);
    }
    private void VerifyResolve(IAddress address, int domainStartBits, IVmStackValue recordTypeStackValue)
    {
        VmValueCellSlice domain = TonDomainName.ToVmStackValue(TestDomain);
        VmStack stack = new([
            domain with { StartBits = domainStartBits },
            recordTypeStackValue
        ]);

        _client.Verify(x => x.RunSmcMethod(address, "dnsresolve", stack, It.IsAny<CancellationToken>()));
    }
}