using NTon.TLB;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.Base.TLB.HashMaps;

public class KeySlice(ArraySegment<byte> payload, int bitsCount)
{
    public static KeySlice Empty { get; } = new(ArraySegment<byte>.Empty, 0);
    public int BitsLength { get; } = bitsCount;
    public int BitsAvailable => BitsLength - BitsUsed;
    public int BitsUsed { get; private set; }
    public int BitIndex => BitsHelper.BitsInByte - BitNumber;
    public int BitNumber { get; private set; } = BitsHelper.BitsInByte;
    public int ByteIndex { get; private set; }
    internal ArraySegment<byte> Payload { get; } = payload;
    public KeySlice(ref CellSlice slice, int bitsCount)
        : this(slice.LoadBitsAsBytes(bitsCount).ToArray(), bitsCount) { }
    public bool LoadBit()
    {
        bool value = (Payload[ByteIndex] & BitsHelper.GetReadBitMask(BitNumber)) != 0;
        IncrBit();

        return value;
    }
    public void SkipBits(int bitsCount) => IncrBit(bitsCount);
    public KeySlice Slice(int bitsCount)
    {
        int bitsUsed = BitsUsed;
        KeySlice keySlice = new(Payload, bitsUsed + bitsCount)
        {
            BitNumber = BitNumber,
            ByteIndex = ByteIndex,
            BitsUsed = BitsUsed
        };

        return keySlice;
    }
    public void Serialize(ref CellBuilder builder)
    {
        CellSlice slice = ToSlice();
        builder.StoreSlice(ref slice);
    }
    public CellSlice ToSlice()
    {
        CellSlice slice = Cell.BeginParse(Payload, bitsCount: BitsLength);
        slice.SkipBits(BitsUsed);

        return slice;
    }
    private void IncrBit(int bitsCount = 1)
    {
        if (bitsCount < BitNumber)
        {
            BitNumber -= bitsCount;
        }
        else if (bitsCount == BitNumber)
        {
            BitNumber = BitsHelper.BitsInByte;
            ByteIndex++;
        }
        else
        {
            ByteIndex += Math.DivRem(BitIndex + bitsCount, BitsHelper.BitsInByte, out int bitsLeft);
            BitNumber = BitsHelper.BitsInByte - bitsLeft;
        }

        BitsUsed += bitsCount;
    }
}