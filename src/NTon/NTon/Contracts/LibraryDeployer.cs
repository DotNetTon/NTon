using NTon.Base.TLB;
using NTon.Base.TLB.Messages;
using NTon.TLB;
using NTon.TLB.Cells;
using NTon.TonClient;

namespace NTon.Contracts;

/// <summary>
/// Represents the smart contract for deploying a library.
/// </summary>
/// <seealso href="https://docs.ton.org/mandarin/develop/data-formats/library-cells"/>
public class LibraryDeployer : SmartContract
{
    private static readonly Cell ContractCode = Cell.FromBase64("te6ccgEBBgEAMAABFP8A9KQT9LzyyAsBAgEgAgMCAtEEBQAG8vABAAU8AGAAGTtRHL7BsjJIPsE7VSA=");
    private readonly Any _libraryCode;
    public LibraryDeployer(ITonClient client, Cell libraryCode, Workchain workchain = Workchain.Masterchain)
        : base(client, new StateInit { Code = ContractCode, Data = libraryCode }, workchain)
    {
        if (libraryCode.Type != CellType.Ordinary)
            throw new ArgumentException("A smart contract must be represented as an ordinary cell.", nameof(libraryCode));

        _libraryCode = new(libraryCode);
    }
    public override ITLBSchema GetDeployBody() => _libraryCode;
}