using NTon.FEC.TL;

namespace NTon.FEC;

/// <summary>
/// Exposes an FEC protocol factory that creates encoders and decoders.
/// The factory has a fixed symbol size.
/// </summary>
public interface IFecProtocol
{
    /// <summary>
    /// The name of the FEC protocol.
    /// </summary>
    string Name { get; }

    /// <summary>
    /// The symbol size.
    /// </summary>
    int SymbolSize { get; }

    /// <summary>
    /// Creates a decoder for the receiving encoded data.
    /// </summary>
    /// <param name="dataSize">The data length.</param>
    /// <returns>The FEC decoder.</returns>
    IFecDecoder GetDecoder(int dataSize);

    /// <summary>
    /// Creates an encoder for the sending source data.
    /// </summary>
    /// <param name="data">The source data.</param>
    /// <returns>The FEC encoder.</returns>
    IFecEncoder GetEncoder(ReadOnlyMemory<byte> data);

    /// <summary>
    /// Returns FEC Object Transmission Information (OTI) as TL schema.
    /// </summary>
    /// <param name="dataSize">The data length.</param>
    /// <returns>The FEC Object Transmission Information (OTI) as TL schema.</returns>
    IFecType GetOti(int dataSize);

    /// <summary>
    /// Retrieves a buffer for FEC symbols with a size of <see cref="SymbolSize"/> from the array pool.
    /// After use, it should be returned via the method <see cref="ReturnBuffer(byte[])"/>
    /// </summary>
    /// <returns>The buffer.</returns>
    byte[] RentBuffer();

    /// <summary>
    /// Returns an array to the pool that was previously obtained using the <see cref="RentBuffer()"/> method.
    /// </summary>
    /// <param name="buffer"></param>
    void ReturnBuffer(byte[] buffer);
}