using System.Text;
using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed class GenerationContext
{
    private readonly Dictionary<string, GeneratedType> _generatedTypes = new();
    private readonly List<Method> _methods = [];

    public string FormatRecords()
    {
        var stringBuilder = new StringBuilder();

        foreach (var generatedType in _generatedTypes.Values)
        {
            if (generatedType is Record record)
            {
                stringBuilder.AppendLine(record.Format());
            }
        }

        return stringBuilder.ToString();
    }

    public string FormatMethods()
    {
        var stringBuilder = new StringBuilder();

        foreach (var method in _methods)
        {
            stringBuilder.AppendLine(method.Format());
        }

        return stringBuilder.ToString();
    }

    public void AddMethod(Method method)
    {
        _methods.Add(method);

        foreach (var generatedType in method.GetAllGeneratedTypes())
        {
            if (generatedType is Record or Array)
            {
                _generatedTypes[generatedType.GetTypeName()] = generatedType;
            }
        }
    }

    public void AddComponent(string componentName, IOpenApiSchema schema)
    {
        var generatedTypes = GetOrGenerateTypes(componentName, schema);

        foreach (var type in generatedTypes)
        {
            if (type is Record or Array)
            {
                _generatedTypes[type.GetTypeName()] = type;
            }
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

        return schema.Type switch
        {
            JsonSchemaType.Boolean => [new Primitive("bool")],
            JsonSchemaType.Integer => [new Primitive(GetIntegerType(schema.Format))],
            JsonSchemaType.Number => [new Primitive(GetNumberType(schema.Format))],
            JsonSchemaType.String => [new Primitive(GetStringType(schema.Format))],
            JsonSchemaType.Object => GetOrGenerateRecordType(generatedTypeName, schema),
            JsonSchemaType.Array => GetOrGenerateArrayType(generatedTypeName, schema),
            // TODO: handle these cases
            JsonSchemaType.Null => throw new ArgumentOutOfRangeException(),
            null => [],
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
            var types = GetOrGenerateTypes($"{generatedTypeName}_{parameterName}", property.Value);

            generatedTypes.AddRange(types);

            // TODO: handle nullable types
            parameters.Add(new Parameter(parameterName, types.Last(), false));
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
            return [new Array("global::System.Collections.Generic.List<object>")];
        }

        var generatedItemTypes = GetOrGenerateTypes(generatedTypeName, schema.Items);

        var itemType = generatedItemTypes.Last();

        generatedItemTypes.Add(
            new Array($"global::System.Collections.Generic.List<{itemType.GetTypeName()}>")
        );

        return generatedItemTypes;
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
