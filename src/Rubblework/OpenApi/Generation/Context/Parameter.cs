namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Parameter(string Name, GeneratedType Type, bool IsNullable)
    : IGenerationElement
{
    public string Format()
    {
        var name = IsReservedKeywordName() ? $"@{Name}" : Name;
        var type = IsNullable ? $"{Type.GetTypeName()}?" : Type.GetTypeName();

        return $"{type} {name}";
    }

    private bool IsReservedKeywordName()
    {
        return Name
            is "object"
                or "string"
                or "bool"
                or "byte"
                or "char"
                or "decimal"
                or "double"
                or "short"
                or "int"
                or "long"
                or "sbyte"
                or "float"
                or "ushort"
                or "uint"
                or "ulong"
                or "void";
    }
}
