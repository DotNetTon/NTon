using NTon.TLB;

namespace NTon.Base.TLB.Text;

/// <summary>
/// https://docs.ton.org/develop/smart-contracts/guidelines/internal-messages#messages-with-encrypted-comments
/// </summary>
[TLBSchema(0x2167DA4B, "EncryptedComment")]
public record EncryptedComment : OpCodeTLBSchema<EncryptedComment>, IDeserializableTLBSchema<EncryptedComment>
{
    public override void Serialize(ref CellBuilder builder)
    {
        throw new NotImplementedException();
    }
    public static EncryptedComment Deserialize(ref CellSlice slice)
    {
        throw new NotImplementedException();
    }
}