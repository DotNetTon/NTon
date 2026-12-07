namespace NTon.TWM;

public class TWMException : Exception
{
    public ExitCode ExitCode { get; } = ExitCode.WrongOperation;
    public TWMException(string message) : base(message) { }
    public TWMException(string message, ExitCode exitCode) : base(message) => ExitCode = exitCode;
}