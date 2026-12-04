using System.Globalization;
using System.Text.Json;

namespace Rubblework.OpenApi.Generation.Context;

internal static class GenerationUtils
{
    internal static string FormatStringLiteral(string value)
    {
        return JsonSerializer.Serialize(value);
    }

    internal static string GetNormalizedName(string name)
    {
        name = IsReservedKeywordName(name) ? $"@{name}" : name;

        if (name.Length > 0 && char.IsDigit(name[0]))
        {
            return $"_{name}";
        }

        return name.Replace('$', '_')
            .Replace('.', '_')
            .Replace(',', '_')
            .Replace(';', '_')
            .Replace('*', '_')
            .Replace('#', '_')
            .Replace('%', '_')
            .Replace('^', '_')
            .Replace('&', '_')
            .Replace('(', '_')
            .Replace(')', '_')
            .Replace(']', '_')
            .Replace('[', '_')
            .Replace('<', '_')
            .Replace('>', '_')
            .Replace('{', '_')
            .Replace('}', '_')
            .Replace('?', '_')
            .Replace('"', '_')
            .Replace('/', '_')
            .Replace('|', '_')
            .Replace('-', '_')
            .Replace('+', '_')
            .Replace('!', '_')
            .Replace('~', '_')
            .Replace('\'', '_')
            .Replace('\\', '_');
    }

    internal static string GetNormalizedEnumMemberName(string value)
    {
        var normalizedName = GetNormalizedName(value);
        var isEscaped = normalizedName.StartsWith("@", StringComparison.Ordinal);
        var identifier = isEscaped ? normalizedName.Substring(1) : normalizedName;
        var characters = identifier
            .Select(
                (character, index) => IsIdentifierCharacter(character, index == 0) ? character : '_'
            )
            .ToArray();
        var name = new string(characters);

        if (name.Length == 0)
        {
            name = "Value";
        }

        return isEscaped ? $"@{name}" : name;
    }

    internal static string? GetObsoleteAttribute(string? deprecatedMessage, string? applyOnHint)
    {
        if (deprecatedMessage is null)
        {
            return null;
        }

        var applyOnPrefix = string.IsNullOrEmpty(applyOnHint) ? "" : $"{applyOnHint}: ";

        return string.IsNullOrEmpty(deprecatedMessage)
            ? $"[{applyOnPrefix}global::System.ObsoleteAttribute]"
            : $"[{applyOnPrefix}global::System.ObsoleteAttribute(\"{deprecatedMessage}\")]";
    }

    private static bool IsReservedKeywordName(string name)
    {
        return name
            is "abstract"
                or "as"
                or "base"
                or "bool"
                or "break"
                or "byte"
                or "case"
                or "catch"
                or "char"
                or "checked"
                or "class"
                or "const"
                or "continue"
                or "decimal"
                or "default"
                or "delegate"
                or "do"
                or "double"
                or "else"
                or "enum"
                or "event"
                or "explicit"
                or "extern"
                or "false"
                or "finally"
                or "fixed"
                or "float"
                or "for"
                or "foreach"
                or "goto"
                or "if"
                or "implicit"
                or "in"
                or "int"
                or "interface"
                or "internal"
                or "is"
                or "lock"
                or "long"
                or "namespace"
                or "new"
                or "null"
                or "object"
                or "operator"
                or "out"
                or "override"
                or "params"
                or "private"
                or "protected"
                or "public"
                or "readonly"
                or "ref"
                or "return"
                or "sbyte"
                or "sealed"
                or "short"
                or "sizeof"
                or "stackalloc"
                or "static"
                or "string"
                or "struct"
                or "switch"
                or "this"
                or "throw"
                or "true"
                or "try"
                or "typeof"
                or "uint"
                or "ulong"
                or "unchecked"
                or "unsafe"
                or "ushort"
                or "using"
                or "virtual"
                or "void"
                or "volatile"
                or "while"
                or "or"
                or "allows"
                or "alias"
                or "and"
                or "ascending"
                or "args"
                or "async"
                or "await"
                or "by"
                or "closed"
                or "descending"
                or "dynamic"
                or "equals"
                or "extension"
                or "field"
                or "file"
                or "from"
                or "get"
                or "global"
                or "group"
                or "init"
                or "into"
                or "join"
                or "let"
                or "managed"
                or "nameof"
                or "nint"
                or "not"
                or "notnull"
                or "nuint"
                or "on"
                or "orderby"
                or "partial"
                or "record"
                or "remove"
                or "required"
                or "safe"
                or "scoped"
                or "select"
                or "set"
                or "unmanaged"
                or "union"
                or "value"
                or "var"
                or "when"
                or "where"
                or "with"
                or "yield";
    }

    private static bool IsIdentifierCharacter(char character, bool isStart)
    {
        var category = char.GetUnicodeCategory(character);

        if (
            category
            is UnicodeCategory.UppercaseLetter
                or UnicodeCategory.LowercaseLetter
                or UnicodeCategory.TitlecaseLetter
                or UnicodeCategory.ModifierLetter
                or UnicodeCategory.OtherLetter
                or UnicodeCategory.LetterNumber
        )
        {
            return true;
        }

        return character == '_'
            || (
                !isStart
                && category
                    is UnicodeCategory.NonSpacingMark
                        or UnicodeCategory.SpacingCombiningMark
                        or UnicodeCategory.DecimalDigitNumber
                        or UnicodeCategory.ConnectorPunctuation
                        or UnicodeCategory.Format
            );
    }
}
