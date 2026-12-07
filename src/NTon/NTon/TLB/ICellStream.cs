using NTon.TLB.Cells;

namespace NTon.TLB;

/// <summary>
/// Exposes a stream for cell operations.
/// </summary>
public interface ICellStream
{
    /// <summary>
    /// The total data length in bytes.
    /// </summary>
    int BytesLength { get; }

    /// <summary>
    /// The total data length in bits.
    /// </summary>
    int BitsLength { get; }

    /// <summary>
    /// The bit index in the <see cref="ByteIndex">current byte</see>.
    /// Starts from zero.
    /// </summary>
    int BitIndex { get; }

    /// <summary>
    /// <para>The number of the bit in the current byte.</para>
    /// <para>Starts from <see cref="Utils.BitsHelper.BitsInByte"/>.</para>
    /// </summary>
    public int BitNumber { get; }

    /// <summary>
    /// The current byte index in the data.
    /// Starts from zero.
    /// </summary>
    int ByteIndex { get; }

    /// <summary>
    /// The number of bytes available for use (read/write).
    /// </summary>
    int BytesAvailable { get; }

    /// <summary>
    /// The number of bits already used (read/written).
    /// </summary>
    int BitsUsed { get; }

    /// <summary>
    /// The number of bits available for use (read/write).
    /// </summary>
    int BitsAvailable { get; }

    /// <summary>
    /// TRUE if the <see cref="BitIndex"/> is not in the zero position.
    /// </summary>
    bool BitsAreShifted { get; }

    /// <summary>
    /// The maximum number of <see cref="Cell">references</see>.
    /// </summary>
    int RefsCount { get; }

    /// <summary>
    /// The current <see cref="Cell">cells</see> index in the reference array.
    /// Starts from zero.
    /// </summary>
    int RefIndex { get; }

    /// <summary>
    /// The number of <see cref="Cell">references</see> available for use (read/write).
    /// </summary>
    int RefsAvailable { get; }

    /// <summary>
    /// Checks whether the specified number of bits is available for reading/writing.
    /// </summary>
    /// <param name="bitsCount">The number of bits.</param>
    /// <returns>Available or not.</returns>
    bool AreBitsAvailable(int bitsCount);

    /// <summary>
    /// Checks whether the specified number of references is available for reading/writing.
    /// </summary>
    /// <param name="refsCount">The number of references.</param>
    /// <returns>Available or not.</returns>
    bool AreRefsAvailable(int refsCount);
}