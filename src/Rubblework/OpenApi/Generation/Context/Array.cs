using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Array(GeneratedType WrappedType, bool IsNullable, bool UniqueElements)
    : GeneratedType(IsNullable),
        ICodeFormatter
{
    public CodeSnippet Format(GeneratedType? ownerType)
    {
        return CodeSnippet
            .FromString($"{GetCollectionType()}<")
            .WithIdentifier(WrappedType)
            .WithString(">");
    }

    public override string GetTypeName()
    {
        return $"{GetCollectionType()}<{WrappedType.GetTypeName()}>";
    }

    private string GetCollectionType()
    {
        return UniqueElements
            ? "global::System.Collections.Generic.HashSet"
            : "global::System.Collections.Generic.List";
    }
}
