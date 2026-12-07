using System.Reflection;

namespace NTon.Utils;

public static class LookupSchemaExtensions
{
    public static readonly IReadOnlyList<string> SkipAssemblyName = new[]
    {
        "System.".ToLower(),
        "Microsoft.".ToLower(),
        "Newtonsoft.".ToLower(),
        "Castle.".ToLower(),
        "DynamicProxy".ToLower(),
        "Moq".ToLower(),
        "xunit".ToLower()
    }.AsReadOnly();
    public static bool SkipAssembly(this Assembly assembly)
    {
        if (assembly.IsDynamic)
            return true;

        string assemblyName = assembly.GetName().FullName.ToLower();

        return SkipAssemblyName.Any(assemblyName.StartsWith);
    }
    public static MethodInfo GetImplementedMethod(this Type sourceType, Type interfaceType, MethodInfo methodInfo)
    {
        MethodInfo[] targetMethods = sourceType.GetInterfaceMap(interfaceType).TargetMethods;
        MethodInfo? method = null;

        foreach (MethodInfo targetMethod in targetMethods)
        {
            if (
                targetMethod.Name.EndsWith(methodInfo.Name) &&
                targetMethod.ReturnType == methodInfo.ReturnType
            )
            {
                if (method is not null)
                {
                    throw new AmbiguousMatchException(
                        $"Ambiguous method '{methodInfo.Name}' found for the type '{sourceType.FullName}'" +
                        $" with the interface '{interfaceType.FullName}'."
                    );
                }

                method = targetMethod.DeclaringType != methodInfo.DeclaringType
                    ? targetMethod
                    : methodInfo;
            }
        }

        if (method is null)
        {
            throw new Exception(
                $"Not found method '{methodInfo.Name}' for the type '{sourceType.FullName}'" +
                $" with the interface '{interfaceType.FullName}'."
            );
        }

        return method;
    }
}