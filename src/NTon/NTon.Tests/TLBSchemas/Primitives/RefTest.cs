using System.Text.Json;
using NTon.Base.TLB;
using NTon.Json;
using NTon.TLB.Cells;

namespace NTon.Tests.TLBSchemas;

public class RefTest
{
    private static readonly TransactionIdent Id = new() { Hash = Hash.CreateRandom(), Lt = 1234567890 };

    [Fact]
    public void SerializeToCell()
    {
        Ref<TransactionIdent> refValue = new(Id);
        Cell cell = refValue.ToCell();

        Assert.Equal(0, cell.BitsCount);
        Assert.Equal(1, cell.Refs.Count);
        Assert.Equal(Id, cell.Load<Ref<TransactionIdent>>().Value);
    }

    [Fact]
    public void SerializeToJson()
    {
        Ref<TransactionIdent> refValue = new(Id);
        string idJson = Id.AsJson();
        string refValueJson = refValue.AsJson();

        Assert.Equal(idJson, refValueJson);
        Assert.Equal(refValue, JsonSerializer.Deserialize<Ref<TransactionIdent>>(idJson));
    }
}