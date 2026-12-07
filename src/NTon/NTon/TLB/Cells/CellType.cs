namespace NTon.TLB.Cells;

/// <summary>
/// Type of cell.
/// </summary>
public enum CellType : byte
{
    /// <summary>
    /// Ordinary cells responsible for carrying information.
    /// </summary>
    /// <seealso href="https://docs.ton.org/develop/data-formats/cell-boc#cell"/>
    Ordinary = 0x00,

    /// <summary>
    /// Pruned branches are Cells that represent deleted subtrees of Cells.
    /// </summary>
    /// <seealso href="https://docs.ton.org/develop/data-formats/exotic-cells#pruned-branch"/>
    Pruned = 0x01,

    /// <summary>
    /// Library reference cells are used for using libraries in smart contracts.
    /// </summary>
    /// <seealso href="https://docs.ton.org/develop/data-formats/exotic-cells#library-reference"/>
    Library = 0x02,

    /// <summary>
    /// Merkle Proof cells are used to verify that a portion of the Cell tree data belongs to the full tree.
    /// </summary>
    /// <seealso href="https://docs.ton.org/develop/data-formats/exotic-cells#library-reference"/>
    MerkleProof = 0x03,

    /// <summary>
    /// Merkle update cells are always have 2 refs and behave like a Merkle proof for both of them.
    /// </summary>
    /// <seealso href="https://docs.ton.org/develop/data-formats/exotic-cells#library-reference"/>
    MerkleUpdate = 0x04
}