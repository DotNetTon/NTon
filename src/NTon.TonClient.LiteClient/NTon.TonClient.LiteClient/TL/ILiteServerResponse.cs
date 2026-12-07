using NTon.TL;

namespace NTon.TonClient.LiteClient.TL;

/// <summary>
/// Exposes a Lite server response on a <see cref="ILiteServerRequest{T}">Lite server request</see>.
/// </summary>
public interface ILiteServerResponse : IDeserializableTLSchema;