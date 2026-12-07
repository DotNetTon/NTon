using NTon.TonClient.JsonRpc;

namespace NTon.TonClient.TonStream;

public class TonStreamException(string message, int code = 0, object? data = null) : Exception(message)
{
    public int Code { get; } = code;
    public object? ErrorData { get; } = data;
    public TonStreamException(JsonRpcError jsonRpcError)
        : this(jsonRpcError.Message, jsonRpcError.Code, jsonRpcError.Data) { }
}