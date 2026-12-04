using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation.Format;

internal sealed class CodeSnippetWriter(
    Dictionary<string, GeneratedType> types,
    IGeneratedTypeNamePolicy generatedTypeNamePolicy
) : ICodeSnippetRewriter
{
    public string RewriteTypeReference(GeneratedType generatedType)
    {
        if (generatedType is INamedGeneratedType namedType)
        {
            return generatedTypeNamePolicy.Format(namedType.Name);
        }

        if (generatedType is ICodeFormatter formatter)
        {
            return formatter.Format(types, null).Compile(this);
        }

        return generatedType.GetTypeName();
    }

    public string RewriteDeclarationName(INamedGeneratedType namedType)
    {
        return generatedTypeNamePolicy.Format(namedType.Name);
    }
}
