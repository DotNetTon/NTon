using NTon.Base.TLB;
using NTon.Base.TLB.Crypto;
using NTon.Base.TLB.Currency;
using NTon.TLB;
using NTon.TLB.Cells;

namespace NTon.Tests.TLBSchemas;

public class AnyTest
{
    private static readonly byte[] Data
        = Convert.FromHexString("8E81278ABD8C0607913780E444866C66DACF956BC45DC60ED329347AC77E3D69BED41714");

    [Fact]
    public void DefaultEmpty()
    {
        Any any = new();
        Assert.True(any.SourceCell.IsEmpty());
    }

    [Fact]
    public void AnyEquals()
    {
        Any any1 = new(new Coins(123456789));
        Any any2 = new(new Coins(123456789));

        Assert.Equal(any1, any2);
    }

    [Fact]
    public void AnyNotEquals()
    {
        Any any1 = new(new Coins(123456789));
        Any any2 = new(new Coins(987654321));

        Assert.NotEqual(any1, any2);
    }

    [Fact]
    public void EmptyOpCode()
    {
        Assert.Null(Any.Empty.OpCode);
        Assert.Null(new Any().OpCode);
        Assert.Null(new Any(new Cell(new byte[] { 0x00, 0x00, 0x00, 0x01 }, bitsCount: 31)).OpCode);
    }

    [Fact]
    public void OpCode()
    {
        uint opCode = 2390828938U;
        
        Assert.Equal(
            opCode,
            new Any(new Cell(new byte[] { 0x8E, 0x81, 0x27, 0x8A })).OpCode
        );
        Assert.Equal(opCode, new Any(new SigPubKey()).OpCode);
        Assert.Equal(opCode, SigPubKey.OpCode);
        Assert.True(TLBSchemaMap.OpCodeMap.ContainsKey(opCode));
    }

    [Fact]
    public void Cast()
    {
        // don't have opcode
        Any any = new(new Cell(new byte[] { 0x00 }));
        Assert.Throws<InvalidOperationException>(any.Cast);

        // unknown schema
        any = new(new Cell(new byte[] { 0x00, 0x01, 0x02, 0x03 }));
        Assert.Throws<InvalidOperationException>(any.Cast);

        // invalid data
        any = new(new Cell(new byte[] { 0x8E, 0x81, 0x27, 0x8A }));
        Assert.Throws<CellSliceException>(any.Cast);

        // known schema
        any = new(new Cell(Data));
        Assert.IsType<SigPubKey>(any.Cast());

        // correct use extension
        ITLBSchema tlbSchema = any;
        Assert.IsType<SigPubKey>(tlbSchema.Cast());

        // incorrect use extension
        Assert.Throws<InvalidCastException>(() => new SigPubKey().Cast());
    }

    [Fact]
    public void TryCast()
    {
        // don't have opcode
        Any any = new(new Cell(new byte[] { 0x00 }));
        Assert.False(any.TryCast(out _));

        // unknown schema
        any = new(new Cell(new byte[] { 0x00, 0x01, 0x02, 0x03 }));
        Assert.False(any.TryCast(out _));

        // invalid data
        any = new(new Cell(new byte[] { 0x8E, 0x81, 0x27, 0x8A }));
        Assert.Throws<CellSliceException>(() => any.TryCast(out _));

        // known schema
        any = new(new Cell(Data));
        Assert.True(any.TryCast(out IOpCodeTLBSchema? schema));
        Assert.IsType<SigPubKey>(schema);

        // correct use extension
        ITLBSchema tlbSchema = any;
        Assert.True(tlbSchema.TryCast(out schema));
        Assert.IsType<SigPubKey>(schema);

        // incorrect use extension
        Assert.Throws<InvalidCastException>(() => new SigPubKey().TryCast(out _));
    }

    [Fact]
    public void TryCastTo()
    {
        // don't have opcode
        Any any = new(new Cell(new byte[] { 0x00 }));
        Assert.False(any.TryCastTo<SigPubKey>(out _));

        // unknown schema
        any = new(new Cell(new byte[] { 0x00, 0x01, 0x02, 0x03 }));
        Assert.False(any.TryCastTo<SigPubKey>(out _));

        // invalid data
        any = new(new Cell(new byte[] { 0x8E, 0x81, 0x27, 0x8A }));
        Assert.Throws<CellSliceException>(() => any.TryCastTo<SigPubKey>(out _));

        // invalid type
        Assert.False(any.TryCastTo<CertificateEnv>(out _));

        // known schema
        any = new(new Cell(Data));
        Assert.True(any.TryCastTo<SigPubKey>(out _));

        // correct use extension
        ITLBSchema tlbSchema = any;
        Assert.True(tlbSchema.TryCastTo<SigPubKey>(out _));

        // incorrect use extension
        Assert.Throws<InvalidCastException>(() => new SigPubKey().TryCastTo<SigPubKey>(out _));
    }

    [Fact]
    public void CastTo()
    {
        // invalid data
        Any any = new(new Cell(new byte[] { 0x8E, 0x81, 0x27, 0x8A }));
        Assert.Throws<CellSliceException>(() => any.CastTo<SigPubKey>());

        // known schema
        any = new(new Cell(Data));
        Assert.IsType<SigPubKey>(any.CastTo<SigPubKey>());

        // correct use extension
        ITLBSchema tlbSchema = any;
        Assert.IsType<SigPubKey>(tlbSchema.CastTo<SigPubKey>());

        // incorrect use extension
        Assert.Throws<InvalidCastException>(() => new SigPubKey().CastTo<SigPubKey>());
    }
}