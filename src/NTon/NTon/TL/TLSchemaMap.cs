using System.Collections.Frozen;
using System.Reflection;
using System.Runtime.CompilerServices;
using NTon.Utils;

namespace NTon.TL;

public static class TLSchemaMap
{
    /// <summary>
    /// The dictionary of <see cref="ITLSchema">TL schemas</see>,
    /// where key is an opcode and value is a <see cref="TLSchemaConstuctor">TL schema constructor</see>.
    /// </summary>
    public static FrozenDictionary<uint, TLSchemaConstuctor> OpCodeMap { get; private set; }
        = FrozenDictionary<uint, TLSchemaConstuctor>.Empty;

    /// <summary>
    /// The dictionary of <see cref="IDeserializableTLSchema">TL schemas with an opcode</see>,
    /// where key is a <see cref="Type"/> of a TL schema and value is a <see cref="TLSchemaConstuctor">TL schema constructor</see>.
    /// </summary>
    public static FrozenDictionary<Type, TLSchemaConstuctor> TypeMap { get; private set; }
        = FrozenDictionary<Type, TLSchemaConstuctor>.Empty;

    private static readonly  Type SchemaInterface = typeof(ITLSchema);
    private static readonly Type DeserializeInterface = typeof(IDeserializableTLSchema);
    private static readonly MethodInfo DeserializeMethodInfo;
    private static readonly MethodInfo MetaDataMethodInfo;
    private static readonly Lock SyncRoot = new();
    private static readonly HashSet<string> ProcessedAssemblies = [];
    static TLSchemaMap()
    {
        if (!DeserializeInterface.IsAssignableTo(SchemaInterface))
            throw new Exception($"Interface '{DeserializeInterface.Name}' isn't assignable to interface '{SchemaInterface.Name}'.");

        DeserializeMethodInfo = DeserializeInterface.GetMethod(nameof(IDeserializableTLSchema.Deserialize))
            ?? throw new Exception($"Not found method '{nameof(IDeserializableTLSchema.Deserialize)}' of the interface '{DeserializeInterface.Name}'.");

        PropertyInfo metaDataPropertyInfo = SchemaInterface.GetProperty(nameof(ITLSchema.MetaData))
            ?? throw new Exception($"Not found property '{nameof(ITLSchema.MetaData)}' of the interface '{SchemaInterface.Name}'.");

        MetaDataMethodInfo = metaDataPropertyInfo.GetGetMethod()
            ?? throw new Exception($"Not found method '{nameof(ITLSchema.MetaData)}' for the interface '{SchemaInterface.Name}'.");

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
            Dictionary<uint, TLSchemaConstuctor> schemaMap = new(OpCodeMap);
            Dictionary<Type, TLSchemaConstuctor> typeMap = new(TypeMap);

            for (int i = 0, count = allTypes.Length; i < count; i++)
            {
                Type type = allTypes[i];

                if (type.IsAbstract || type.IsInterface || !type.IsAssignableTo(SchemaInterface))
                    continue;

                if (!type.IsAssignableTo(DeserializeInterface))
                {
                    throw new Exception(
                        $"Type {type.FullName} is assignable to {SchemaInterface.Name}, " +
                        $"but isn't assignable to {DeserializeInterface.Name}"
                    );
                }

                try
                {
                    RuntimeHelpers.RunClassConstructor(type.TypeHandle);

                    MethodInfo deserializeMethod = type.GetImplementedMethod(DeserializeInterface, DeserializeMethodInfo);
                    TLSchemaConstuctor constructor = deserializeMethod.CreateDelegate<TLSchemaConstuctor>();
                    MethodInfo metaDataMethod = type.GetImplementedMethod(SchemaInterface, MetaDataMethodInfo);
                    TLSchemaAttribute attribute = (TLSchemaAttribute?)metaDataMethod.Invoke(null, null)
                        ?? type.GetCustomAttribute<TLSchemaAttribute>()
                        ?? throw new Exception($"Type '{type.FullName}' doesn't have an attribute '{nameof(TLSchemaAttribute)}'.");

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
    public static void LoadSchemas(Type _) { }

    /// <summary>
    /// Deserializes a new instance of a TL schema from a <see cref="TLReader"/>.
    /// </summary>
    /// <remarks>A schema type will be detected by the read opcode.</remarks>
    /// <param name="reader">The TL schema reader.</param>
    /// <returns>The deserialized TL schema.</returns>
    /// <exception cref="TLReaderException"/>
    /// <inheritdoc cref="IDeserializableTLSchema.Deserialize(ref TLReader)"/>
    public static IDeserializableTLSchema Deserialize(ref TLReader reader)
    {
        uint opCode = reader.ReadUInt32();

        if (!OpCodeMap.TryGetValue(opCode, out TLSchemaConstuctor? constructor))
            throw new TLReaderException($"Unknown TL schema with opcode '0x{opCode.ToHex()}'.", ref reader);

        return constructor(ref reader);
    }

    /// <summary>
    /// Deserializes a new instance of a TL schema from a byte array.
    /// </summary>
    /// <param name="data">The byte array.</param>
    /// <inheritdoc cref="Deserialize(ref TLReader)"/>
    public static IDeserializableTLSchema Deserialize(ReadOnlySpan<byte> data)
    {
        TLReader reader = new(data);
        IDeserializableTLSchema instance = Deserialize(ref reader);
        reader.EndRead();

        return instance;
    }

    /// <summary>
    /// Deserializes a new instance of a specified TL schema from a byte array.
    /// </summary>
    /// <typeparam name="T">The type of TL schema.</typeparam>
    /// <param name="data">The byte array.</param>
    /// <returns>The deserialized TL schema.</returns>
    /// <exception cref="TLReaderException"/>
    /// <inheritdoc cref="TLReader.ReadSchema{T}"/>
    public static T DeserializeSchema<T>(ReadOnlySpan<byte> data)
        where T : IDeserializableTLSchema
    {
        TLReader reader = new(data);
        T instance = reader.ReadSchema<T>();
        reader.EndRead();

        return instance;
    }
}