using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.TLB.Cells.Exotic;

namespace NTon.Proofs;

public class MerkleProof<T>
    where T : IDeserializableTLBSchema<T>
{
    public T Data { get; }

    [JsonIgnore]
    public MerkleProofCell Cell { get; }

    [JsonIgnore]
    public Hash Hash { get; } = Hash.Zero;
    public MerkleProof(T data)
    {
        Data = data;
        Cell = MerkleProofCell.FromCell(data.ToCell());
    }
    public MerkleProof(Cell cell)
    {
        if (cell is not MerkleProofCell merkleProofCell)
            throw new ArgumentException($"{nameof(CellType.MerkleProof)} cell needed.", nameof(cell));

        Cell = merkleProofCell;
        Cell dataCell = cell.Refs[0];

        Data = dataCell.Load<T>();
        Hash = dataCell.GetHash();
    }
    public virtual void Verify()
    {
        if (!Cell.Verify())
            throw new Exception("Proof not verified.");
    }
}