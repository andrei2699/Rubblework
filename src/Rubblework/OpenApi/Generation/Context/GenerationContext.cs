using System.Text;
using Microsoft.OpenApi;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed class GenerationContext
{
    private readonly Dictionary<string, Record> _records = new();
    private readonly List<Method> _methods = [];

    public string FormatRecords()
    {
        var stringBuilder = new StringBuilder();

        foreach (var recordsValue in _records.Values)
        {
            stringBuilder.AppendLine(recordsValue.Format());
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
    }

    public void AddComponent(string componentName, IOpenApiSchema schema)
    {
        var records = CreateRecordFromObject(componentName, schema);

        foreach (var record in records)
        {
            _records.Add(record.Name, record);
        }
    }

    public StringOrRecord GetOrCreateResponseValue(string methodName, IOpenApiSchema schema)
    {
        if (TryGetExistingRecord(schema, out var stringOrRecord))
        {
            return stringOrRecord;
        }

        var parameterType = GetParameterType(schema);

        if (parameterType is not "object")
        {
            return parameterType;
        }

        var records = CreateRecordFromObject($"{methodName}Response", schema);

        var responseRecord = records.Last();

        foreach (var record in records)
        {
            _records.Add(record.Name, record);
        }

        return responseRecord;
    }

    public static string GetParameterType(IOpenApiSchema schema)
    {
        return schema.Type switch
        {
            JsonSchemaType.Boolean => "bool",
            JsonSchemaType.Integer => GetIntegerType(schema.Format),
            JsonSchemaType.Number => GetNumberType(schema.Format),
            JsonSchemaType.String => GetStringType(schema.Format),
            _ => "object",
        };
    }

    private List<Record> CreateRecordFromObject(string name, IOpenApiSchema schema)
    {
        var records = new List<Record>();
        var properties = schema.Properties ?? new Dictionary<string, IOpenApiSchema>();

        var recordParameters = properties
            .Select(property => CreateRecordParameter(name, property, records))
            .ToList();

        records.Add(new Record(name, recordParameters));
        return records;
    }

    // TODO: handle nullable types
    private Parameter CreateRecordParameter(
        string name,
        KeyValuePair<string, IOpenApiSchema> property,
        List<Record> records
    )
    {
        var parameterName = property.Key;
        var parameterSchema = property.Value;
        string type;

        var parameterType = GetParameterType(parameterSchema);

        if (parameterType is not "object")
        {
            return new Parameter(parameterName, parameterType, false);
        }

        switch (parameterSchema.Type)
        {
            case JsonSchemaType.Object:
            {
                // if (TryGetExistingRecord(parameterSchema, out var stringOrRecord) && stringOrRecord is Record existingRecord)
                // {
                //     return existingRecord.;
                // }

                var internalObjectName = $"{name}_{parameterName}";
                type = internalObjectName;
                records.AddRange(CreateRecordFromObject(internalObjectName, parameterSchema));

                return new Parameter(parameterName, type, false);
            }
            case JsonSchemaType.Array when parameterSchema.Items is null:
            {
                var internalObjectName = $"{name}_{parameterName}";
                type = $"global::System.Collections.Generic.List<{internalObjectName}>";
                return new Parameter(parameterName, type, false);
            }
            case JsonSchemaType.Array:
            {
                var itemsType = GetParameterType(parameterSchema.Items);

                if (itemsType is not "object")
                {
                    type = $"global::System.Collections.Generic.List<{itemsType}>";
                }
                else
                {
                    var internalObjectName = $"{name}_{parameterName}";
                    type = $"global::System.Collections.Generic.List<{internalObjectName}>";
                    records.AddRange(
                        CreateRecordFromObject(internalObjectName, parameterSchema.Items)
                    );
                }

                return new Parameter(parameterName, type, false);
            }
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private bool TryGetExistingRecord(IOpenApiSchema schema, out StringOrRecord stringOrRecord)
    {
        if (
            schema is OpenApiSchemaReference { Reference.Id: not null } reference
            && _records.TryGetValue(reference.Reference.Id, out var existingRecord)
        )
        {
            stringOrRecord = existingRecord;
            return true;
        }

        stringOrRecord = default;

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
