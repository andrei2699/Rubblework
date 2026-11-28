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

    public ResponseValue GetOrCreateResponseValue(string methodName, IOpenApiSchema schema)
    {
        switch (schema.Type)
        {
            case JsonSchemaType.Object:
            {
                var properties = schema.Properties ?? new Dictionary<string, IOpenApiSchema>();

                var recordParameters = new List<Parameter>();

                foreach (var property in properties)
                {
                    // TODO: call recursive
                    var type = property.Value.Type switch
                    {
                        JsonSchemaType.Null => "Void",
                        JsonSchemaType.Boolean => "bool",
                        JsonSchemaType.Integer => GetIntegerType(property.Value.Format),
                        JsonSchemaType.Number => GetNumberType(property.Value.Format),
                        JsonSchemaType.String => GetStringType(property.Value.Format),
                        // TODO: handle array and object
                        _ => throw new ArgumentOutOfRangeException(),
                    };
                    // TODO: get existing ref
                    // TODO: handle nullable types
                    recordParameters.Add(new Parameter(property.Key, type, false));
                }

                var name = $"{methodName}Response";
                var responseRecord = new Record(name, recordParameters);

                _records.Add(name, responseRecord);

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

    private static string GetIntegerType(string? format)
    {
        return format switch
        {
            "uint16" => "System.UInt16",
            "uint32" => "System.UInt32",
            "uint64" => "System.UInt64",
            "int16" => "System.Int16",
            "int32" => "System.Int32",
            "int64" => "System.Int64",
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
            // TODO: handle the format
            _ => "string",
        };
    }
}
