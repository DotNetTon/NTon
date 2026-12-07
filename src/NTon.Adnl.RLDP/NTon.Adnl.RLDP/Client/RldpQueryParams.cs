using NTon.Adnl.RLDP.TL;
using NTon.FEC;
using NTon.TL;

namespace NTon.Adnl.RLDP;

public class RldpQueryParams
{
    public ITLSchema Request { get; }
    public Hash QueryId { get; }
    public IFecProtocol FecProtocol { get; }
    public RldpVersion RldpVersion { get; }
    public int MaxAnswerSize { get; }
    public TimeSpan Timeout { get; }
    public RldpQuery RldpQuery { get; } 
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(30);
    private readonly byte[] _queryData;
    public RldpQueryParams(
        ITLSchema request,
        Hash? queryId = null,
        IFecProtocol? fecProtocol = null,
        RldpVersion rldpVersion = RldpVersion.V2,
        int maxAnswerSize = 263168,
        TimeSpan? timeout = null
    )
    {
        Request = request;
        QueryId = queryId ?? Hash.CreateRandom();
        FecProtocol = fecProtocol ?? TonRaptorQ.Instance;
        RldpVersion = rldpVersion;
        MaxAnswerSize = maxAnswerSize;
        Timeout = timeout ?? DefaultTimeout;
        RldpQuery = new()
        {
            QueryId = QueryId,
            Data = new(Request),
            MaxAnswerSize = MaxAnswerSize,
            Timeout = (int)DateTimeOffset.UtcNow.Add(Timeout).ToUnixTimeSeconds()
        };
        _queryData = RldpQuery.ToBytes(true);
    }
    public RldpSender CreateSender(Hash? transferId = null)
        => RldpSender.Create(RldpVersion, transferId ?? Hash.CreateRandom(), FecProtocol, _queryData);
}