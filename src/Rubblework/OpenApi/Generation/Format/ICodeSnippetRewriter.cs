using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation.Format;

internal interface ICodeSnippetRewriter
{
    string RewriteTypeReference(GeneratedType generatedType);

    string RewriteDeclarationName(INamedGeneratedType namedType);
}
