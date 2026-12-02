using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal closed record RecordField(string Name, string? DeprecatedMessage) : ICodeFormatter
{
    public abstract CodeSnippet Format(
        Dictionary<string, GeneratedType> context,
        GeneratedType? ownerType
    );

    public string GetNormalizedName()
    {
        var name = IsReservedKeywordName() ? $"@{Name}" : Name;

        if (name.Length > 0 && char.IsDigit(name[0]))
        {
            return $"_{name}";
        }

        name = name.Replace('$', '_')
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

        return name;
    }

    protected CodeSnippet GetDeprecatedAttributeSnippetIfNeeded(GeneratedType? ownerType)
    {
        var applyOn = ownerType is Record ? "property" : null;

        var obsoleteAttribute = GenerationUtils.GetObsoleteAttribute(DeprecatedMessage, applyOn);

        return obsoleteAttribute is not null
            ? CodeSnippet.FromString(obsoleteAttribute)
            : CodeSnippet.FromString("");
    }

    private bool IsReservedKeywordName()
    {
        return Name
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
                or "or"
                or "orderby"
                or "partial"
                or "partial"
                or "record"
                or "remove"
                or "required"
                or "safe"
                or "scoped"
                or "select"
                or "set"
                or "unmanaged"
                or "unmanaged"
                or "union"
                or "value"
                or "var"
                or "when"
                or "where"
                or "where"
                or "with"
                or "yield";
    }
}
