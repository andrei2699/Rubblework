using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record VoidType() : GeneratedType(false), ICodeFormatter
{
    public override string GetTypeName() => "void";

    public CodeSnippet Format(Dictionary<string, GeneratedType> context, GeneratedType? ownerType)
    {
        return CodeSnippet.FromString(GetTypeName());
    }
}
