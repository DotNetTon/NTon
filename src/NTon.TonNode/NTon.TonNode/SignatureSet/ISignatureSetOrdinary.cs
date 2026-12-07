using NTon.TL;
using NTon.TonNode.TL;

namespace NTon.TonNode.SignatureSet;

public interface ISignatureSetOrdinary : ISignatureSet
{
    int ISignatureSet.DataToSignSize => TonBlockId.PayloadSize;
    void ISignatureSet.SerializeDataToSign(IBlockIdExt blockIdExt, ref TLWriter writer) => 
        TonBlockId.Serialize(blockIdExt, ref writer);
}