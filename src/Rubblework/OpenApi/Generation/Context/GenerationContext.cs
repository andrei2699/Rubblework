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
        if (
            schema is OpenApiSchemaReference { Reference.Id: not null } reference
            && _records.TryGetValue(reference.Reference.Id, out var existingRecord)
        )
        {
            return existingRecord;
        }

        switch (schema.Type)
        {
            case JsonSchemaType.Object:
            {
                var records = CreateRecordFromObject($"{methodName}Response", schema);

                var responseRecord = records.Last();

                foreach (var record in records)
                {
                    _records.Add(record.Name, record);
                }

                return responseRecord;
            }
            case JsonSchemaType.Array:
                return "abc";
            case JsonSchemaType.Null:
            // TODO: what to do in this case ? (Void?)
            {
                return "Void?";
            }
            case JsonSchemaType.Boolean:
                return "bool";
            case JsonSchemaType.Integer:
                return GetIntegerType(schema.Format);
            case JsonSchemaType.Number:
                return GetNumberType(schema.Format);
            case JsonSchemaType.String:
                return GetStringType(schema.Format);
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    private static List<Record> CreateRecordFromObject(string name, IOpenApiSchema schema)
    {
        var records = new List<Record>();
        var properties = schema.Properties ?? new Dictionary<string, IOpenApiSchema>();

        var recordParameters = new List<Parameter>();

        foreach (var property in properties)
        {
            var parameterName = property.Key;
            var parameterSchema = property.Value;
            string type;
            switch (parameterSchema.Type)
            {
                case JsonSchemaType.Null:
                    type = "Void";
                    break;
                case JsonSchemaType.Boolean:
                    type = "bool";
                    break;
                case JsonSchemaType.Integer:
                    type = GetIntegerType(parameterSchema.Format);
                    break;
                case JsonSchemaType.Number:
                    type = GetNumberType(parameterSchema.Format);
                    break;
                case JsonSchemaType.String:
                    type = GetStringType(parameterSchema.Format);
                    break;
                case JsonSchemaType.Object:
                    var internalObjectName = $"{name}_{parameterName}";
                    type = internalObjectName;
                    records.AddRange(CreateRecordFromObject(internalObjectName, parameterSchema));
                    break;
                default:
                    // TODO: handle array
                    throw new ArgumentOutOfRangeException();
            }

            // TODO: get existing ref
            // TODO: handle nullable types
            recordParameters.Add(new Parameter(parameterName, type, false));
        }

        records.Add(new Record(name, recordParameters));
        return records;
    }

    public static string GetParameterType(IOpenApiSchema schema)
    {
        return schema.Type switch
        {
            JsonSchemaType.Boolean => "bool",
            JsonSchemaType.Integer => GetIntegerType(schema.Format),
            JsonSchemaType.Number => GetNumberType(schema.Format),
            JsonSchemaType.String => GetStringType(schema.Format),
            _ => throw new ArgumentOutOfRangeException(),
        };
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
