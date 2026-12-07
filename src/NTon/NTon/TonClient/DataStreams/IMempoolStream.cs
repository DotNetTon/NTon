using NTon.Base.TLB.Messages;

namespace NTon.TonClient.DataStreams;

public interface IMempoolStream : IDataStream
{
    delegate void MessageEvent(Message message);
    event MessageEvent OnMessage;
}