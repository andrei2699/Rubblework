using System.Text;
using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal static class ParameterSerializer
{
    internal static string FormatHeaders(IGeneratedTypeLookup context, List<Parameter> headers)
    {
        var statements = new StringBuilder();

        foreach (var header in headers)
        {
            var parameterName = header.GetNormalizedName();
            var value = GetParameterStringValue(context, header);
            statements.AppendLine(
                $$"""
                if ({{parameterName}} is not null)
                {
                    requestMessage.Headers.Add("{{header.Name}}", {{value}});
                }
                """
            );
        }

        return statements.ToString();
    }

    internal static string FormatUrl(
        IGeneratedTypeLookup context,
        string url,
        List<Parameter> pathParameters,
        List<Parameter> queryParameters
    )
    {
        var formattedUrl = pathParameters.Aggregate(url, (current, pathParameter) =>
            current.Replace(
                $"{{{pathParameter.Name}}}",
                $"{{({GetPathParameterStringValue(context, pathParameter)})}}"
            )
        );

        var urlExpression =
            pathParameters.Count == 0 ? $"\"{formattedUrl}\"" : $"$\"{formattedUrl}\"";

        var queryStatements = new StringBuilder();
        foreach (var queryParameter in queryParameters)
        {
            queryStatements.AppendLine(FormatQueryParameter(context, queryParameter));
        }

        return queryStatements.Length > 0
            ? $$"""
                   var query = new global::System.Collections.Generic.List<string>();
                   {{queryStatements}}
                   var queryString = global::System.String.Join("&", query);
                   if (queryString.Length > 0)
                   {
                       queryString = $"?{queryString}";
                   }
                   var url = {{urlExpression}} + queryString;
                """
            : $"""
                    var url = {urlExpression};

                """;
    }

    private static string FormatQueryParameter(IGeneratedTypeLookup context, Parameter parameter)
    {
        var parameterName = parameter.GetNormalizedName();
        var type = context[parameter.TypeReference.Name];
        var body = type switch
        {
            Array array => FormatQueryArrayParameter(context, parameter, array, parameterName),
            Record record => FormatQueryRecordParameter(context, parameter, record, parameterName),
            Dictionary dictionary => FormatQueryDictionaryParameter(
                context,
                parameter,
                dictionary,
                parameterName
            ),
            _ =>
                $"query.Add({FormatQueryPair(parameter.Name, GetParameterStringValue(context, parameter), parameter.AllowReserved)});",
        };
        return WrapIfNotNull(parameterName, body);
    }

    private static string FormatQueryArrayParameter(
        IGeneratedTypeLookup context,
        Parameter parameter,
        Array array,
        string parameterName
    )
    {
        if (parameter is { Style: ParameterSerializationStyle.Form, Explode: true })
        {
            var itemValue = EscapeQueryValue(
                GetParameterValueString(context, array.WrappedTypeReference, "value"),
                parameter.AllowReserved
            );
            return $$"""
                foreach (var value in {{parameterName}})
                {
                    query.Add({{FormatEncodedQueryPair(parameter.Name, itemValue)}});
                }
                """;
        }

        var separator = parameter.Style switch
        {
            ParameterSerializationStyle.Form => "%2C",
            ParameterSerializationStyle.SpaceDelimited => "%20",
            ParameterSerializationStyle.PipeDelimited => "%7C",
            _ => throw new InvalidOperationException(
                $"Query array parameter '{parameter.Name}' uses unsupported style '{parameter.Style}'."
            ),
        };
        var serializedItems = GetJoinedQueryArrayValues(context, parameter, array, separator);

        return $"query.Add({FormatEncodedQueryPair(parameter.Name, serializedItems)});";
    }

    private static string GetJoinedQueryArrayValues(
        IGeneratedTypeLookup context,
        Parameter parameter,
        Array array,
        string separator
    )
    {
        var itemValue = EscapeQueryValue(
            GetParameterValueString(context, array.WrappedTypeReference, "value"),
            parameter.AllowReserved
        );
        var separatorLiteral = GenerationUtils.FormatStringLiteral(separator);
        var parameterName = parameter.GetNormalizedName();

        return $"global::System.String.Join({separatorLiteral}, global::System.Linq.Enumerable.Select({parameterName}, value => {itemValue}))";
    }

    private static string FormatQueryRecordParameter(
        IGeneratedTypeLookup context,
        Parameter parameter,
        Record record,
        string parameterName
    )
    {
        if (parameter.Style == ParameterSerializationStyle.DeepObject)
        {
            var statements = new StringBuilder();
            AppendDeepObjectQueryProperties(
                context,
                record,
                parameterName,
                GenerationUtils.FormatStringLiteral(parameter.Name),
                parameter.AllowReserved,
                statements
            );
            return statements.ToString();
        }

        if (parameter.Style != ParameterSerializationStyle.Form)
        {
            throw new InvalidOperationException(
                $"Query object parameter '{parameter.Name}' uses unsupported style '{parameter.Style}'."
            );
        }

        var body = new StringBuilder();
        if (parameter.Explode)
        {
            foreach (var property in record.Parameters)
            {
                var propertyName = property.GetNormalizedName();
                var propertyValue = GetParameterValueString(
                    context,
                    property.TypeReference,
                    $"{parameterName}.{propertyName}"
                );
                var addProperty =
                    $"query.Add({FormatQueryPair(property.Name, propertyValue, parameter.AllowReserved)});";
                body.AppendLine(
                    IsNullable(context, property)
                        ? WrapIfNotNull($"{parameterName}.{propertyName}", addProperty)
                        : addProperty
                );
            }
        }
        else
        {
            var serializedValuesName = $"{parameterName}SerializedValues";
            body.AppendLine(
                $"var {serializedValuesName} = new global::System.Collections.Generic.List<string>();"
            );
            foreach (var property in record.Parameters)
            {
                var propertyName = property.GetNormalizedName();
                var propertyValue = GetParameterValueString(
                    context,
                    property.TypeReference,
                    $"{parameterName}.{propertyName}"
                );
                var propertyKey = GenerationUtils.FormatStringLiteral(property.Name);
                var additions = $"""
                    {serializedValuesName}.Add(global::System.Uri.EscapeDataString({propertyKey}));
                    {serializedValuesName}.Add({EscapeQueryValue(
                        propertyValue,
                        parameter.AllowReserved
                    )});
                    """;
                body.AppendLine(
                    IsNullable(context, property)
                        ? WrapIfNotNull($"{parameterName}.{propertyName}", additions)
                        : additions
                );
            }

            body.AppendLine(
                $"query.Add({FormatEncodedQueryPair(parameter.Name, $"global::System.String.Join(\"%2C\", {serializedValuesName})")});"
            );
        }

        return body.ToString();
    }

    private static string FormatQueryDictionaryParameter(
        IGeneratedTypeLookup context,
        Parameter parameter,
        Dictionary dictionary,
        string parameterName
    )
    {
        if (
            parameter.Style
            is not (ParameterSerializationStyle.Form or ParameterSerializationStyle.DeepObject)
        )
        {
            throw new InvalidOperationException(
                $"Query object parameter '{parameter.Name}' uses unsupported style '{parameter.Style}'."
            );
        }

        var value = GetParameterValueString(
            context,
            dictionary.WrappedTypeReference,
            "entry.Value"
        );
        var addValue =
            $"query.Add({FormatQueryPairExpression("entry.Key", value, parameter.AllowReserved)});";

        if (parameter.Style == ParameterSerializationStyle.DeepObject)
        {
            var keyExpression =
                $"({GenerationUtils.FormatStringLiteral(parameter.Name)} + \"[\" + entry.Key + \"]\")";
            addValue =
                $"query.Add({FormatQueryPairExpression(keyExpression, value, parameter.AllowReserved)});";
        }
        else if (!parameter.Explode)
        {
            var valuesName = $"{parameterName}SerializedValues";
            return $$"""
                var {{valuesName}} = new global::System.Collections.Generic.List<string>();
                foreach (var entry in {{parameterName}})
                {
                    {{valuesName}}.Add(global::System.Uri.EscapeDataString(entry.Key));
                    {{valuesName}}.Add({{EscapeQueryValue(value, parameter.AllowReserved)}});
                }
                query.Add({{FormatEncodedQueryPair(
                    parameter.Name,
                    $"global::System.String.Join(\"%2C\", {valuesName})"
                )}});
                """;
        }

        return $$"""
            foreach (var entry in {{parameterName}})
            {
                {{addValue}}
            }
            """;
    }

    private static void AppendDeepObjectQueryProperties(
        IGeneratedTypeLookup context,
        Record record,
        string valueExpression,
        string keyExpression,
        bool allowReserved,
        StringBuilder statements
    )
    {
        foreach (var property in record.Parameters)
        {
            var propertyName = property.GetNormalizedName();
            var nestedValue = $"{valueExpression}.{propertyName}";
            var nestedKey = $"({keyExpression} + \"[{property.Name}]\")";
            var nestedType = context[property.TypeReference.Name];

            if (nestedType is Record nestedRecord)
            {
                if (IsNullable(context, property))
                {
                    statements.AppendLine(
                        $$"""
                        if ({{nestedValue}} is not null)
                        {
                        """
                    );
                }

                AppendDeepObjectQueryProperties(
                    context,
                    nestedRecord,
                    nestedValue,
                    nestedKey,
                    allowReserved,
                    statements
                );
                if (IsNullable(context, property))
                {
                    statements.AppendLine("}");
                }

                continue;
            }

            var propertyValue = GetParameterValueString(
                context,
                property.TypeReference,
                nestedValue
            );
            var addProperty =
                $"query.Add({FormatQueryPairExpression(nestedKey, propertyValue, allowReserved)});";
            statements.AppendLine(
                IsNullable(context, property)
                    ? WrapIfNotNull(nestedValue, addProperty)
                    : addProperty
            );
        }
    }

    private static bool IsNullable(IGeneratedTypeLookup context, Parameter parameter)
    {
        return parameter.IsNullable
            || parameter.TypeReference.IsNullable
            || context[parameter.TypeReference.Name].IsNullable;
    }

    private static string FormatQueryPair(string name, string value, bool allowReserved)
    {
        return FormatQueryPairExpression(
            GenerationUtils.FormatStringLiteral(name),
            value,
            allowReserved
        );
    }

    private static string FormatEncodedQueryPair(string name, string value)
    {
        var escapedName =
            $"global::System.Uri.EscapeDataString({GenerationUtils.FormatStringLiteral(name)})";
        return $"{escapedName} + \"=\" + {value}";
    }

    private static string FormatQueryPairExpression(
        string nameExpression,
        string value,
        bool allowReserved
    )
    {
        var escapedName = $"global::System.Uri.EscapeDataString({nameExpression})";
        var escapedValue = EscapeQueryValue(value, allowReserved);
        return $"{escapedName} + \"=\" + {escapedValue}";
    }

    private static string EscapeQueryValue(string value, bool allowReserved)
    {
        var escapedValue = $"global::System.Uri.EscapeDataString({value})";
        if (!allowReserved)
        {
            return escapedValue;
        }

        return new[]
        {
            (Encoded: "%3A", Character: ":"),
            (Encoded: "%2F", Character: "/"),
            (Encoded: "%3F", Character: "?"),
            (Encoded: "%23", Character: "#"),
            (Encoded: "%5B", Character: "["),
            (Encoded: "%5D", Character: "]"),
            (Encoded: "%40", Character: "@"),
            (Encoded: "%21", Character: "!"),
            (Encoded: "%24", Character: "$"),
            (Encoded: "%26", Character: "&"),
            (Encoded: "%27", Character: "'"),
            (Encoded: "%28", Character: "("),
            (Encoded: "%29", Character: ")"),
            (Encoded: "%2A", Character: "*"),
            (Encoded: "%2B", Character: "+"),
            (Encoded: "%2C", Character: ","),
            (Encoded: "%3B", Character: ";"),
            (Encoded: "%3D", Character: "="),
        }.Aggregate(escapedValue, (current, reservedCharacter) =>
            $"{current}.Replace(\"{reservedCharacter.Encoded}\", \"{reservedCharacter.Character}\")"
        );
    }

    private static string WrapIfNotNull(string expression, string body)
    {
        return $$"""
            if ({{expression}} is not null)
            {
            {{body}}
            }
            """;
    }

    private static string GetParameterStringValue(IGeneratedTypeLookup context, Parameter parameter)
    {
        var parameterName = parameter.GetNormalizedName();
        return GetParameterValueString(context[parameter.TypeReference.Name], parameterName);
    }

    private static string GetParameterValueString(
        IGeneratedTypeLookup context,
        GeneratedTypeReference typeReference,
        string valueExpression
    )
    {
        return GetParameterValueString(context[typeReference.Name], valueExpression);
    }

    private static string GetParameterValueString(GeneratedType type, string valueExpression)
    {
        return type switch
        {
            EnumType { Kind: EnumKind.String } =>
                $"global::System.Text.Json.JsonSerializer.Deserialize<string>(global::System.Text.Json.JsonSerializer.Serialize({valueExpression}))!",
            EnumType => $"global::System.Text.Json.JsonSerializer.Serialize({valueExpression})",
            Primitive { Name: "string" } => valueExpression,
            Primitive { Name: "bool" } => $"{valueExpression}.ToString().ToLowerInvariant()",
            _ =>
                $"global::System.Convert.ToString({valueExpression}, global::System.Globalization.CultureInfo.InvariantCulture)!",
        };
    }

    private static string GetPathParameterStringValue(
        IGeneratedTypeLookup context,
        Parameter parameter
    )
    {
        var parameterName = parameter.GetNormalizedName();
        var type = context[parameter.TypeReference.Name];
        switch (type)
        {
            case Array array:
                return GetPathArrayValue(context, parameter, array, parameterName);
            case Record record:
                return GetPathRecordValue(context, parameter, record, parameterName);
            case Dictionary dictionary:
                return GetPathDictionaryValue(context, parameter, dictionary, parameterName);
            default:
            {
                var value = EscapePathValue(GetParameterValueString(type, parameterName));
                return parameter.Style switch
                {
                    ParameterSerializationStyle.Simple => value,
                    ParameterSerializationStyle.Label => $"\".\" + {value}",
                    ParameterSerializationStyle.Matrix =>
                        $"{GetMatrixParameterPrefix(parameter.Name)} + {value}",
                    _ => throw new InvalidOperationException(
                        $"Path parameter '{parameter.Name}' uses unsupported style '{parameter.Style}'."
                    ),
                };
            }
        }
    }

    private static string GetPathArrayValue(
        IGeneratedTypeLookup context,
        Parameter parameter,
        Array array,
        string parameterName
    )
    {
        var itemValue = EscapePathValue(
            GetParameterValueString(context, array.WrappedTypeReference, "value")
        );

        if (parameter is { Style: ParameterSerializationStyle.Matrix, Explode: true })
        {
            var item = $"\";{parameter.Name}=\" + {itemValue}";
            return $"global::System.String.Concat(global::System.Linq.Enumerable.Select({parameterName}, value => {item}))";
        }

        var separator = parameter.Style switch
        {
            ParameterSerializationStyle.Simple => ",",
            ParameterSerializationStyle.Label when parameter.Explode => ".",
            ParameterSerializationStyle.Label => ",",
            ParameterSerializationStyle.Matrix => ",",
            _ => throw new InvalidOperationException(
                $"Path array parameter '{parameter.Name}' uses unsupported style '{parameter.Style}'."
            ),
        };

        var joined =
            $"global::System.String.Join(\"{separator}\", global::System.Linq.Enumerable.Select({parameterName}, value => {itemValue}))";
        return parameter.Style switch
        {
            ParameterSerializationStyle.Simple => joined,
            ParameterSerializationStyle.Label => $"\".\" + {joined}",
            ParameterSerializationStyle.Matrix =>
                $"{GetMatrixParameterPrefix(parameter.Name)} + {joined}",
            _ => joined,
        };
    }

    private static string GetPathRecordValue(
        IGeneratedTypeLookup context,
        Parameter parameter,
        Record record,
        string parameterName
    )
    {
        if (
            parameter.Style
            is not (
                ParameterSerializationStyle.Simple
                or ParameterSerializationStyle.Label
                or ParameterSerializationStyle.Matrix
            )
        )
        {
            throw new InvalidOperationException(
                $"Path object parameter '{parameter.Name}' uses unsupported style '{parameter.Style}'."
            );
        }

        var entries = new List<string>();
        foreach (var property in record.Parameters)
        {
            var propertyName = property.GetNormalizedName();
            var propertyValue = $"{parameterName}.{propertyName}";
            var encodedValue = EscapePathValue(
                GetParameterValueString(context, property.TypeReference, propertyValue)
            );
            var propertyKey = GenerationUtils.FormatStringLiteral(property.Name);

            var encodedKey = $"global::System.Uri.EscapeDataString({propertyKey})";
            entries.Add(
                (IsNullable(context, property) ? $"{propertyValue} is null ? null : " : "")
                    + (parameter.Explode ? $"{encodedKey} + \"=\" + {encodedValue}" : encodedKey)
            );
            if (!parameter.Explode)
            {
                entries.Add(
                    (IsNullable(context, property) ? $"{propertyValue} is null ? null : " : "")
                        + encodedValue
                );
            }
        }

        var separator = parameter is { Style: ParameterSerializationStyle.Matrix, Explode: true }
            ? ";"
            : ",";
        var joined =
            "global::System.String.Join(\""
            + separator
            + "\", global::System.Linq.Enumerable.Where(new string?[] { "
            + string.Join(", ", entries)
            + " }, value => value is not null))";

        return parameter.Style switch
        {
            ParameterSerializationStyle.Simple => joined,
            ParameterSerializationStyle.Label => $"\".\" + {joined}",
            ParameterSerializationStyle.Matrix when parameter.Explode =>
                $"""({joined}).Length == 0 ? "" : ";" + ({joined})""",
            ParameterSerializationStyle.Matrix =>
                $"{GetMatrixParameterPrefix(parameter.Name)} + {joined}",
            _ => joined,
        };
    }

    private static string GetPathDictionaryValue(
        IGeneratedTypeLookup context,
        Parameter parameter,
        Dictionary dictionary,
        string parameterName
    )
    {
        if (
            parameter.Style
            is not (
                ParameterSerializationStyle.Simple
                or ParameterSerializationStyle.Label
                or ParameterSerializationStyle.Matrix
            )
        )
        {
            throw new InvalidOperationException(
                $"Path object parameter '{parameter.Name}' uses unsupported style '{parameter.Style}'."
            );
        }

        const string key = "global::System.Uri.EscapeDataString(entry.Key)";
        var value = EscapePathValue(
            GetParameterValueString(context, dictionary.WrappedTypeReference, "entry.Value")
        );
        var pair = parameter.Explode ? $"{key} + \"=\" + {value}" : $"{key} + \",\" + {value}";
        var separator = parameter is { Style: ParameterSerializationStyle.Matrix, Explode: true }
            ? ";"
            : ",";
        var joined =
            $"global::System.String.Join(\"{separator}\", global::System.Linq.Enumerable.Select({parameterName}, entry => {pair}))";

        return parameter.Style switch
        {
            ParameterSerializationStyle.Simple => joined,
            ParameterSerializationStyle.Label => $"\".\" + {joined}",
            ParameterSerializationStyle.Matrix when parameter.Explode =>
                $"({joined}).Length == 0 ? \"\" : \";\" + ({joined})",
            ParameterSerializationStyle.Matrix =>
                $"{GetMatrixParameterPrefix(parameter.Name)} + {joined}",
            _ => joined,
        };
    }

    private static string GetMatrixParameterPrefix(string parameterName)
    {
        return $"\";\" + {GenerationUtils.FormatStringLiteral(parameterName)} + \"=\"";
    }

    private static string EscapePathValue(string value)
    {
        return $"global::System.Uri.EscapeDataString({value})";
    }
}
