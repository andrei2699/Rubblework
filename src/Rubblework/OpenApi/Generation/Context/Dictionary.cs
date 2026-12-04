using Rubblework.OpenApi.Generation.Format;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Dictionary(GeneratedTypeReference WrappedTypeReference, bool IsNullable)
    : GeneratedType(IsNullable),
        ICodeFormatter
{
    public override string GetTypeName()
    {
        return $"{GetCollectionType()}<{GetKeyType().GetTypeName()}, {WrappedTypeReference.Name}>";
    }

    public CodeSnippet Format(Dictionary<string, GeneratedType> context, GeneratedType? ownerType)
    {
        var wrappedType = context[WrappedTypeReference.Name];

        return CodeSnippet
            .FromString($"{GetCollectionType()}<")
            .WithTypeReference(GetKeyType())
            .WithString(", ")
            .WithTypeReference(wrappedType)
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
