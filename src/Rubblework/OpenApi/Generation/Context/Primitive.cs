using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Primitive(string Name, bool IsNullable)
    : GeneratedType(IsNullable),
        ICodeFormatter
{
    public override string GetTypeName()
    {
        return IsNullable ? $"{Name}?" : Name;
    }

    public CodeSnippet Format(Dictionary<string, GeneratedType> context, GeneratedType? ownerType)
    {
        return CodeSnippet.FromString(GetTypeName());
    }
}
