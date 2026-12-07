using System.Collections.Frozen;
using System.Reflection;
using System.Runtime.CompilerServices;
using NTon.TLB.Cells;
using NTon.Utils;

namespace NTon.TLB;

public static class TLBSchemaMap
{
    /// <summary>
    /// The dictionary of <see cref="IOpCodeTLBSchema">TL-B schemas with an opcode</see>,
    /// where a key is an opcode and value is a <see cref="TLBSchemaConstructor">TL-B schema constructor</see>.
    /// </summary>
    public static FrozenDictionary<uint, TLBSchemaConstructor> OpCodeMap { get; private set; }
        = FrozenDictionary<uint, TLBSchemaConstructor>.Empty;

    /// <summary>
    /// The dictionary of <see cref="IOpCodeTLBSchema">TL-B schemas with an opcode</see>,
    /// where key is a <see cref="Type"/> of a TL-B schema and value is a <see cref="TLBSchemaConstructor">TL-B schema constructor</see>.
    /// </summary>
    public static FrozenDictionary<Type, TLBSchemaConstructor> TypeMap { get; private set; }
        = FrozenDictionary<Type, TLBSchemaConstructor>.Empty;

    private static readonly Type BaseSchemaInterface = typeof(ITLBSchema);
    private static readonly Type SchemaInterface = typeof(IOpCodeTLBSchema);
    private static readonly Type DeserializeInterface = typeof(IDeserializableTLBSchema<>);
    private static readonly MethodInfo MetaDataMethodInfo;
    private static readonly Lock SyncRoot = new();
    private static readonly HashSet<string> ProcessedAssemblies = [];
    static TLBSchemaMap()
    {
        if (!DeserializeInterface.IsAssignableTo(BaseSchemaInterface))
            throw new Exception($"Interface '{DeserializeInterface.Name}' isn't assignable to interface '{nameof(ITLBSchema)}'.");

        PropertyInfo metaDataPropertyInfo = BaseSchemaInterface.GetProperty(nameof(ITLBSchema.MetaData))
            ?? throw new Exception($"Not found property '{nameof(ITLBSchema.MetaData)}' of the interface '{SchemaInterface.Name}'.");

        MetaDataMethodInfo = metaDataPropertyInfo.GetGetMethod()
            ?? throw new Exception($"Not found method '{nameof(ITLBSchema.MetaData)}' for the interface '{SchemaInterface.Name}'.");

        AppDomain.CurrentDomain.AssemblyLoad += (_, args) => LookupSchemas(args.LoadedAssembly);

        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            LookupSchemas(assembly);
    }
    private static void LookupSchemas(Assembly assembly)
    {
        lock (SyncRoot)
        {
            if (assembly.SkipAssembly() || !ProcessedAssemblies.Add(assembly.GetName().FullName))
                return;

            Type[] allTypes = assembly.GetTypes();
            Dictionary<uint, TLBSchemaConstructor> schemaMap = new(OpCodeMap);
            Dictionary<Type, TLBSchemaConstructor> typeMap = new(TypeMap);

            for (int i = 0, count = allTypes.Length; i < count; i++)
            {
                Type type = allTypes[i];

                if (type.IsAbstract || type.IsInterface || !type.IsAssignableTo(SchemaInterface))
                    continue;

                Type interfaceType = DeserializeInterface.MakeGenericType(type);

                if (!type.IsAssignableTo(interfaceType))
                {
                    throw new Exception(
                        $"Type {type.FullName} is assignable to {SchemaInterface.Name}, " +
                        $"but isn't assignable to {DeserializeInterface.Name}"
                    );
                }

                try
                {
                    RuntimeHelpers.RunClassConstructor(type.TypeHandle);

                    TLBSchemaConstructor constructor = GetDeserializeMethod(type, interfaceType);
                    MethodInfo metaDataMethod = type.GetImplementedMethod(BaseSchemaInterface, MetaDataMethodInfo);
                    TLBSchemaAttribute attribute = (TLBSchemaAttribute?)metaDataMethod.Invoke(null, null)
                        ?? type.GetCustomAttribute<TLBSchemaAttribute>()
                        ?? throw new Exception($"Type '{type.FullName}' doesn't have an attribute '{nameof(TLBSchemaAttribute)}'.");

                    if (schemaMap.ContainsKey(attribute.OpCode))
                        throw new Exception($"Schema '{type.FullName}' duplicate schema '{attribute.Schema}' in map.");

                    if (typeMap.ContainsKey(type))
                        throw new Exception($"Type '{type.FullName}' duplicate schema '{attribute.Schema}' in map.");

                    schemaMap.Add(attribute.OpCode, constructor);
                    typeMap.Add(type, constructor);
                }
                catch (Exception e)
                {
                    throw new Exception($"An error occurred while initializing type '{type.FullName}'.", e);
                }
            }

            OpCodeMap = schemaMap.ToFrozenDictionary();
            TypeMap = typeMap.ToFrozenDictionary();
        }
    }
    private static TLBSchemaConstructor GetDeserializeMethod(Type sourceType, Type interfaceType)
    {
        // looking up the override method in the type of TL-B schema
        MethodInfo? method = sourceType.GetMethod(
            nameof(IDeserializableTLBSchema<>.Deserialize),
            [typeof(Cell)]
        );

        // if it doesn't have override method,
        // use "static virtual" implementation in IDeserializableTLBSchema interface via fallback
        if (method is null)
        {
            method = interfaceType.GetMethod(
                nameof(IDeserializableTLBSchema<>.DeserializeDelegate),
                BindingFlags.Static | BindingFlags.NonPublic
            )
            ?? throw new Exception(
                $"Not found method '{nameof(IDeserializableTLBSchema<>.DeserializeDelegate)}' " +
                $"in the interface '{interfaceType.FullName}'."
            );
        }

        return method.CreateDelegate<TLBSchemaConstructor>();
    }
    public static void LoadSchemas(Type _) { }

    /// <summary>
    /// Returns a constructor of a TL-B schema by <see cref="IOpCodeTLBSchema.OpCode"/>.
    /// </summary>
    /// <param name="opCode">The opcode of the TL-B schema.</param>
    /// <returns>The constructor of the TL-B schema.</returns>
    /// <exception cref="InvalidOperationException"/>
    public static TLBSchemaConstructor GetConstructor(uint opCode)
    {
        if (!OpCodeMap.TryGetValue(opCode, out TLBSchemaConstructor? constructor))
            throw new InvalidOperationException($"Can't find constructor. Unknow schema '0x{opCode.ToHex()}'.");

        return constructor;
    }

    /// <summary>
    /// Returns a constructor of a TL-B schema by <see cref="Type"/>.
    /// </summary>
    /// <typeparam name="T">The type of the TL-B schema.</typeparam>
    /// <returns>The constructor of the TL-B schema.</returns>
    /// <exception cref="InvalidOperationException"/>
    public static TLBSchemaConstructor GetConstructor<T>()
    {
        if (!TypeMap.TryGetValue(typeof(T), out TLBSchemaConstructor? constructor))
            throw new InvalidOperationException($"Can't find constructor. Unknow type '{typeof(T).Name}'.");

        return constructor;
    }
}