namespace NTon.TLB.Cells.Bag;

public class BoCException : IOException
{
    public byte[] BoCData { get; }
    public BoCException(string message, ref BoCWriter writer) : base(message) => BoCData = [.. writer.Data];
    public BoCException(string message, ref BoCReader reader) : base(message) => BoCData = [.. reader.Data];
    public BoCException(string message, ref CompressedBoCReader reader) : base(message) => BoCData = [.. reader.Data];
}