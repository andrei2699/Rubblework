using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation.Format;

internal interface ICodeSnippetRewriter
{
    string Rewrite(FormattingContext context, GeneratedType generatedType);
}
