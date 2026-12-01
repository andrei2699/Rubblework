using Microsoft.OpenApi;
using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed class GenerationContext
{
    private readonly Dictionary<string, GeneratedType> _generatedTypes = new();
    private readonly List<Method> _methods = [];

    public CodeSnippet FormatRecords()
    {
        var codeSnippet = CodeSnippet.FromString("");

        return _generatedTypes.Values.Aggregate(codeSnippet, (current, generatedType) =>
            generatedType switch
            {
                Record record => current.WithSnippet(record.Format()).WithNewLine(),
                Union union => current.WithSnippet(union.Format()).WithNewLine(),
                _ => current,
            }
        );
    }

    public CodeSnippet FormatMethods()
    {
        var codeSnippet = CodeSnippet.FromString("");

        return _methods.Aggregate(codeSnippet, (current, method) =>
            current.WithSnippet(method.Format()).WithNewLine()
        );
    }

    public void AddMethod(Method method)
    {
        _methods.Add(method);

        BackfillTypes(
            method.GetAllGeneratedTypes().Where(generatedType => generatedType is not Primitive)
        );
    }

    public void AddComponent(string componentName, IOpenApiSchema schema)
    {
        var generatedTypes = GetOrGenerateTypes(componentName, schema);

        foreach (var type in generatedTypes.Where(type => type is not Primitive))
        {
            _generatedTypes[type.GetTypeName()] = type;
        }
    }

    public GeneratedType GetOrGenerateType(string generatedTypeName, IOpenApiSchema schema)
    {
        return GetOrGenerateTypes(generatedTypeName, schema).Last();
    }

    private List<GeneratedType> GetOrGenerateTypes(string generatedTypeName, IOpenApiSchema schema)
    {
        if (TryGetExistingGeneratedType(schema, out var existingType))
        {
            return [existingType];
        }

        if (schema.OneOf is not null)
        {
            return GenerateUnions(generatedTypeName, schema.OneOf);
        }

        if (schema.AnyOf is not null)
        {
            return GenerateUnions(generatedTypeName, schema.AnyOf);
        }

        if (schema.AllOf is not null)
        {
            return GenerateAllOf(generatedTypeName, schema.AllOf);
        }

        return schema.Type switch
        {
            JsonSchemaType.Boolean => [new Primitive("bool")],
            JsonSchemaType.Integer => [new Primitive(GetIntegerType(schema.Format))],
            JsonSchemaType.Number => [new Primitive(GetNumberType(schema.Format))],
            JsonSchemaType.String => [new Primitive(GetStringType(schema.Format))],
            JsonSchemaType.Object => GetOrGenerateRecordType(generatedTypeName, schema),
            JsonSchemaType.Array => GetOrGenerateArrayType(generatedTypeName, schema),
            null or JsonSchemaType.Null => [new Primitive("object?")],
            _ => throw new ArgumentOutOfRangeException(),
        };
    }

    private List<GeneratedType> GetOrGenerateRecordType(
        string generatedTypeName,
        IOpenApiSchema schema
    )
    {
        var generatedTypes = new List<GeneratedType>();
        var parameters = new List<Parameter>();
        var properties = schema.Properties ?? new Dictionary<string, IOpenApiSchema>();

        foreach (var property in properties)
        {
            var parameterName = property.Key;
            var parameterSchema = property.Value;
            var types = GetOrGenerateTypes($"{generatedTypeName}_{parameterName}", parameterSchema);

            generatedTypes.AddRange(types);

            // TODO: handle nullable types
            parameters.Add(
                new Parameter(parameterName, types.Last(), false, parameterSchema.Default)
            );
        }

        generatedTypes.Add(new Record(generatedTypeName, parameters));
        return generatedTypes;
    }

    private List<GeneratedType> GetOrGenerateArrayType(
        string generatedTypeName,
        IOpenApiSchema schema
    )
    {
        if (schema.Items is null)
        {
            return [new Array(new Primitive("object"), true, schema.UniqueItems ?? false)];
        }

        var generatedItemTypes = GetOrGenerateTypes(generatedTypeName, schema.Items);

        var itemType = generatedItemTypes.Last();

        generatedItemTypes.Add(new Array(itemType, false, schema.UniqueItems ?? false));

        return generatedItemTypes;
    }

    private List<GeneratedType> GenerateUnions(
        string generatedTypeName,
        IList<IOpenApiSchema> oneOfVariants
    )
    {
        // TODO: handle nullable combinations
        var generatedTypes = new List<GeneratedType>();
        var firstLevelTypes = new List<GeneratedType>();

        for (var index = 0; index < oneOfVariants.Count; index++)
        {
            var oneOf = oneOfVariants[index];
            var types = GetOrGenerateTypes($"{generatedTypeName}_Union_{index}", oneOf);

            firstLevelTypes.Add(types.Last());

            generatedTypes.AddRange(types);
        }

        var uniqueTypesForUnion = firstLevelTypes
            .GroupBy(r => r.GetTypeName())
            .Select(g => g.First())
            .ToList();

        // TODO: handle nullable types
        return [.. generatedTypes, new Union(generatedTypeName, uniqueTypesForUnion)];
    }

    private List<GeneratedType> GenerateAllOf(
        string generatedTypeName,
        IList<IOpenApiSchema> allOfVariants
    )
    {
        var generatedTypes = new List<GeneratedType>();
        var topLevelRecordsToMerge = new List<Record>();

        for (var index = 0; index < allOfVariants.Count; index++)
        {
            var allOf = allOfVariants[index];
            var types = GetOrGenerateTypes($"{generatedTypeName}_AllOf_{index}", allOf);

            var topLevelType = types.Last();
            if (topLevelType is Record record)
            {
                topLevelRecordsToMerge.Add(record);
            }
            else
            {
                throw new InvalidOperationException(
                    $"AllOf variant {index} did not generate a record type."
                );
            }

            generatedTypes.AddRange(types);
        }

        var parameters = topLevelRecordsToMerge
            .SelectMany(record => record.Parameters)
            .GroupBy(p => p.Name)
            .Select(g => g.First())
            .ToList();

        generatedTypes.Add(new Record(generatedTypeName, parameters));

        return generatedTypes;
    }

    private bool TryGetExistingGeneratedType(IOpenApiSchema schema, out GeneratedType generatedType)
    {
        if (
            schema is OpenApiSchemaReference { Reference.Id: not null } reference
            && _generatedTypes.TryGetValue(reference.Reference.Id, out var existingRecord)
        )
        {
            generatedType = existingRecord;
            return true;
        }

        generatedType = default;

        return false;
    }

    private void BackfillTypes(IEnumerable<GeneratedType> generatedTypes)
    {
        foreach (var generatedType in generatedTypes)
        {
            _generatedTypes[generatedType.GetTypeName()] = generatedType;

            switch (generatedType)
            {
                case Record record:
                    BackfillRecordParameterTypes(record);
                    break;
                case Union union:
                    BackfillUnionTypes(union);
                    break;
            }
        }
    }

    private void BackfillUnionTypes(Union union)
    {
        foreach (var unionType in union.Types)
        {
            _generatedTypes[unionType.GetTypeName()] = unionType;
        }
    }

    private void BackfillRecordParameterTypes(Record record)
    {
        foreach (var recordParameter in record.Parameters)
        {
            _generatedTypes[recordParameter.Type.GetTypeName()] = recordParameter.Type;
        }
    }

    private static string GetIntegerType(string? format)
    {
        return format switch
        {
            "uint16" => "global::System.UInt16",
            "uint32" => "global::System.UInt32",
            "uint64" => "global::System.UInt64",
            "int16" => "global::System.Int16",
            "int32" => "global::System.Int32",
            "int64" => "global::System.Int64",
            _ => "int",
        };
    }

    private static string GetNumberType(string? format)
    {
        return format switch
        {
            "float" => "float",
            _ => "double",
        };
    }

    private static string GetStringType(string? format)
    {
        return format switch
        {
            "date" => "global::System.DateOnly",
            "time" => "global::System.TimeOnly",
            "date-time" => "global::System.DateTimeOffset",
            "duration" => "global::System.TimeSpan",
            "uri" or "url" => "global::System.Uri",
            "uuid" or "guid" => "global::System.Guid",
            "byte" => "byte[]",
            "binary" => "global::System.IO.Stream",
            _ => "string",
        };
    }
}
