using System.Net;
using NTon.Adnl.Http.TL;
using NTon.Adnl.RLDP;

namespace NTon.Adnl.Http;

public class TonHttpContent(AdnlHttpClient client, Hash requestId, bool noPayload) : HttpContent
{
    private const int MaxChunkSize = 131072;
    protected override Task SerializeToStreamAsync(Stream stream, TransportContext? context)
        => SerializeToStreamAsync(stream, context, CancellationToken.None);
    protected override async Task SerializeToStreamAsync(
        Stream stream,
        TransportContext? context,
        CancellationToken cancellationToken
    )
    {
        HttpPayloadPart payloadPart;
        int seqNo = 0;

        do
        {
            cancellationToken.ThrowIfCancellationRequested();

            RldpQueryParams queryParams = new(new HttpGetNextPayloadPart
            {
                Id = requestId,
                SeqNo = seqNo++,
                MaxChunkSize = MaxChunkSize
            });

            payloadPart = await client.ExecuteRldpQuery<HttpPayloadPart>(
                queryParams,
                cancellationToken
            ).ConfigureAwait(false);

            await stream.WriteAsync(payloadPart.Data, cancellationToken).ConfigureAwait(false);
        }
        while (!payloadPart.Last);
    }
    protected override bool TryComputeLength(out long length)
    {
        length = 0;

        if (noPayload)
            return true;

        if (Headers.ContentLength.HasValue)
        {
            length = Headers.ContentLength.Value;

            return true;
        }

        return false;
    }
}