using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Dictionary(GeneratedType WrappedType, bool IsNullable)
    : GeneratedType(IsNullable),
        ICodeFormatter
{
    public override string GetTypeName()
    {
        return $"{GetCollectionType()}<{GetKeyType().GetTypeName()}, {WrappedType.GetTypeName()}>";
    }

    public CodeSnippet Format(GeneratedType? ownerType)
    {
        return CodeSnippet
            .FromString($"{GetCollectionType()}<")
            .WithIdentifier(GetKeyType())
            .WithString(", ")
            .WithIdentifier(WrappedType)
            .WithString(">");
    }

    private static Primitive GetKeyType()
    {
        return new Primitive("string", false);
    }

    private static string GetCollectionType()
    {
        return "global::System.Collections.Generic.Dictionary";
    }
}
