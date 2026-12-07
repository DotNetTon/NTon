namespace NTon.Utils;

public interface IBytesStream
{
    /// <summary>
    /// The number of bytes.
    /// </summary>
    int Length { get; }

    /// <summary>
    /// The current position (index) in data.
    /// </summary>
    int Position { get; set; }

    /// <summary>
    /// The number of bytes that available to read/write.
    /// </summary>
    int AvailableLength { get; }

    /// <summary>
    /// Sets <see cref="Position">current position</see> to zero.
    /// </summary>
    void Reset();
}