using NTon.Adnl.Connections.Udp;
using NTon.Adnl.Queries;
using NTon.TL;

namespace NTon.Adnl.RLDP;

public interface IRldpClient : IAdnlUdpClient
{
    int MaxAnswerSize { get; }
    TimeSpan ReceiveTimeout { get; }

    /// <summary>
    /// The list of active RLDP queries.
    /// </summary>
    QueryManager RldpQueryManager { get; }
    Task<T> ExecuteRldpQuery<T>(RldpQueryParams queryParams, CancellationToken cancellationToken = default)
        where T : IDeserializableTLSchema;
}