namespace NTon.Base.TLB.Stack;

public class VmStackReaderException(string message) : InvalidOperationException(message)
{
    public static VmStackReaderException UnexpectedVmStackValue<T>(IVmStackValue actual)
        where T : IVmStackValue
    {
        return new(
            $"Stack value is type of '{actual.GetType().Name}'. '{typeof(T).Name}' excepted."
        );
    }
}