using System.Globalization;
using System.Text.Json.Nodes;
using Microsoft.CodeAnalysis.CSharp;
using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal enum EnumKind
{
    String,
    Integer,
}

internal sealed record EnumValue(string WireValue, string Identifier);

internal sealed record EnumType(
    string Name,
    bool IsNullable,
    EnumKind Kind,
    bool IsUnsigned,
    List<EnumValue> Values
) : GeneratedType(IsNullable), ICodeDeclarationFormatter, INamedGeneratedType
{
    public override string GetTypeName() => Name;

    public CodeSnippet Format(IGeneratedTypeLookup context)
    {
        var members = CodeSnippet.Join("\n", Values.Select(FormatValue));

        var enumDeclaration = CodeSnippet.FromString("");
        if (Kind == EnumKind.String)
        {
            enumDeclaration = enumDeclaration
                .WithString("[global::System.Text.Json.Serialization.JsonConverter(typeof(")
                .WithDeclarationName(this)
                .WithString("_JsonConverter))]\n");
        }

        enumDeclaration = enumDeclaration
            .WithString("public enum ")
            .WithDeclarationName(this)
            .WithString(
                Kind == EnumKind.Integer
                    ? IsUnsigned
                        ? " : ulong"
                        : " : long"
                    : ""
            )
            .WithNewLine()
            .WithString("{\n")
            .WithSnippet(members)
            .WithNewLine()
            .WithString("}");

        return Kind == EnumKind.String
            ? enumDeclaration.WithString("\n\n").WithSnippet(FormatStringConverter())
            : enumDeclaration;
    }

    public string GetMemberIdentifier(JsonNode value)
    {
        var wireValue = GetWireValue(value, Kind);
        return Values.FirstOrDefault(enumValue => enumValue.WireValue == wireValue)?.Identifier
            ?? throw new InvalidOperationException(
                $"Default value '{wireValue}' is not declared in enum '{Name}'."
            );
    }

    internal static string GetWireValue(JsonNode value, EnumKind kind)
    {
        return kind switch
        {
            EnumKind.String => GetStringWireValue(value),
            EnumKind.Integer => GetIntegerWireValue(value),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };
    }

    private static string GetStringWireValue(JsonNode value)
    {
        return value is JsonValue jsonValue && jsonValue.TryGetValue<string>(out var stringValue)
            ? stringValue
            : throw new InvalidOperationException(
                $"String enum contains non-string value '{value}'."
            );
    }

    private static string GetIntegerWireValue(JsonNode value)
    {
        var rawValue = value.ToJsonString();
        return TryNormalizeIntegerValue(rawValue)
            ?? throw new InvalidOperationException(
                $"Integer enum contains invalid value '{rawValue}'."
            );
    }

    private static string? TryNormalizeIntegerValue(string rawValue)
    {
        if (
            long.TryParse(
                rawValue,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var signedValue
            )
        )
        {
            return FormatInteger(signedValue);
        }

        if (
            ulong.TryParse(
                rawValue,
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var unsignedValue
            )
        )
        {
            return FormatInteger(unsignedValue);
        }

        return
            decimal.TryParse(
                rawValue,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out var decimalValue
            )
            && decimal.Truncate(decimalValue) == decimalValue
            ? FormatDecimalInteger(decimalValue)
            : null;
    }

    private static string? FormatDecimalInteger(decimal value)
    {
        if (value is >= long.MinValue and <= long.MaxValue)
        {
            return FormatInteger(decimal.ToInt64(value));
        }

        return value is >= 0 and <= ulong.MaxValue ? FormatInteger(decimal.ToUInt64(value)) : null;
    }

    private static string FormatInteger(long value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }

    private static string FormatInteger(ulong value)
    {
        return value.ToString(CultureInfo.InvariantCulture);
    }

    private CodeSnippet FormatValue(EnumValue value)
    {
        return CodeSnippet
            .FromString("")
            .WithIdentifier(value.Identifier)
            .WithString(Kind == EnumKind.Integer ? $" = {value.WireValue}," : ",");
    }

    private CodeSnippet FormatStringConverter()
    {
        return FormatConverterDeclaration()
            .WithSnippet(FormatConverterConstructor())
            .WithSnippet(FormatReadMethod())
            .WithSnippet(FormatWriteMethod())
            .WithString("}");
    }

    private CodeSnippet FormatConverterDeclaration()
    {
        return CodeSnippet
            .FromString("internal sealed class ")
            .WithDeclarationName(this)
            .WithString("_JsonConverter : global::System.Text.Json.Serialization.JsonConverter<")
            .WithTypeReference(this)
            .WithString(">\n{\n");
    }

    private CodeSnippet FormatConverterConstructor()
    {
        return CodeSnippet
            .FromString("    public ")
            .WithDeclarationName(this)
            .WithString("_JsonConverter() { }\n\n");
    }

    private CodeSnippet FormatReadMethod()
    {
        return CodeSnippet
            .FromString("    public override ")
            .WithTypeReference(this)
            .WithString(
                """
                 Read(ref global::System.Text.Json.Utf8JsonReader reader, global::System.Type typeToConvert, global::System.Text.Json.JsonSerializerOptions options)
                    {
                        if (reader.TokenType != global::System.Text.Json.JsonTokenType.String)
                        {
                            throw new global::System.Text.Json.JsonException();
                        }

                        return reader.GetString() switch
                        {
                """
            )
            .WithSnippet(FormatReadCases())
            .WithString(
                """
                            _ => throw new global::System.Text.Json.JsonException(),
                        };
                    }

                """
            );
    }

    private CodeSnippet FormatReadCases()
    {
        return CodeSnippet.Join(
            "\n",
            Values.Select(value =>
                CodeSnippet
                    .FromString($" {SymbolDisplay.FormatLiteral(value.WireValue, quote: true)} => ")
                    .WithDeclarationName(this)
                    .WithString($".{value.Identifier},")
            )
        );
    }

    private CodeSnippet FormatWriteMethod()
    {
        return CodeSnippet
            .FromString(
                "public override void Write(global::System.Text.Json.Utf8JsonWriter writer,"
            )
            .WithTypeReference(this)
            .WithString(
                """
                 value, global::System.Text.Json.JsonSerializerOptions options)
                    {
                        var wireValue = value switch
                        {
                """
            )
            .WithSnippet(FormatWriteCases())
            .WithString(
                """
                            _ => throw new global::System.Text.Json.JsonException(),
                        };

                        writer.WriteStringValue(wireValue);
                    }
                """
            );
    }

    private CodeSnippet FormatWriteCases()
    {
        return CodeSnippet.Join(
            "\n",
            Values.Select(value =>
                CodeSnippet
                    .FromString(" ")
                    .WithDeclarationName(this)
                    .WithString(
                        $".{value.Identifier} => {SymbolDisplay.FormatLiteral(value.WireValue, quote: true)},"
                    )
            )
        );
    }
}
