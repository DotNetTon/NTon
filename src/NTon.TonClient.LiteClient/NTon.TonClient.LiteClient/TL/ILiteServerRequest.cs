using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <inheritdoc cref="ILiteServerRequest"/>
/// <typeparam name="T">The type of the response object on this request.</typeparam>
public interface ILiteServerRequest<T> : ILiteServerRequest, IDeserializableTLSchema
    where T : ILiteServerResponse;

/// <summary>
/// Exposes a Lite server request.
/// </summary>
public interface ILiteServerRequest;