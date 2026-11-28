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
                        JsonSchemaType.Integer => "int", // TODO: add the rest of the formats
                        JsonSchemaType.Number => "float",
                        JsonSchemaType.String => "string",
                        // TODO: handle array and object
                        _ => throw new ArgumentOutOfRangeException(),
                    };
                    // TOOD: get existing ref
                    // TODO: handle c# keywords
                    recordParameters.Add(new Parameter(property.Key, type));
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
            {
                return "bool";
            }
            case JsonSchemaType.Integer:
            {
                // TODO: handle the format
                return "int";
            }
            case JsonSchemaType.Number:
            {
                // TODO: handle the format
                return "float";
            }
            case JsonSchemaType.String:
            {
                // TODO: handle the format
                return "string";
            }
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}
