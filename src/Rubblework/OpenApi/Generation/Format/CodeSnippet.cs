using System.Text;
using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation.Format;

internal class CodeSnippet
{
    private List<CodeSnippetContent> Contents { get; } = [];

    public static CodeSnippet FromString(string content)
    {
        var codeSnippet = new CodeSnippet();
        codeSnippet.Contents.Add(new CodeSnippetContent.String(content));
        return codeSnippet;
    }

    public static CodeSnippet FromStringNewLine(string content)
    {
        return FromString(content + "\n");
    }

    public static CodeSnippet FromIdentifier(GeneratedType generatedType)
    {
        var codeSnippet = new CodeSnippet();
        codeSnippet.Contents.Add(new CodeSnippetContent.Identifier(generatedType));
        return codeSnippet;
    }

    public static CodeSnippet Join(string separator, IEnumerable<CodeSnippet> snippets)
    {
        var aggregatedSnippets = new List<CodeSnippetContent>();

        foreach (var snippetToAggregate in snippets)
        {
            aggregatedSnippets.AddRange(snippetToAggregate.Contents);
            aggregatedSnippets.Add(new CodeSnippetContent.String(separator));
        }

        if (
            aggregatedSnippets.Count > 0
            && aggregatedSnippets.Last() is CodeSnippetContent.String content
            && content.Value == separator
        )
        {
            aggregatedSnippets.RemoveAt(aggregatedSnippets.Count - 1);
        }

        var snippet = new CodeSnippet();
        snippet.Contents.AddRange(aggregatedSnippets);
        return snippet;
    }

    public CodeSnippet WithTypeName(GeneratedType generatedType)
    {
        Contents.Add(new CodeSnippetContent.TypeName(generatedType));
        return this;
    }

    public CodeSnippet WithIdentifier(GeneratedType generatedType)
    {
        Contents.Add(new CodeSnippetContent.Identifier(generatedType));
        return this;
    }

    public CodeSnippet WithString(string content)
    {
        Contents.Add(new CodeSnippetContent.String(content));
        return this;
    }

    public CodeSnippet WithNewLine()
    {
        return WithString("\n");
    }

    public CodeSnippet WithStringNewLine(string content)
    {
        return WithString(content + "\n");
    }

    public CodeSnippet WithSnippet(CodeSnippet snippet)
    {
        Contents.AddRange(snippet.Contents);
        return this;
    }

    public string Compile(FormattingContext context, ICodeSnippetRewriter rewriter)
    {
        var stringBuilder = new StringBuilder();

        foreach (var content in Contents)
        {
            switch (content)
            {
                case CodeSnippetContent.Identifier identifier:
                    {
                        var type = rewriter.Rewrite(context, identifier.Value);

                        var shouldAppendNullable =
                            identifier.Value.IsNullable && !type.EndsWith("?");

                        stringBuilder.Append(shouldAppendNullable ? $"{type}?" : $"{type}");
                    }
                    break;
                case CodeSnippetContent.TypeName typeName:
                    {
                        var type = rewriter.Rewrite(context, typeName.Value);

                        stringBuilder.Append(type);
                    }
                    break;
                case CodeSnippetContent.String s:
                    stringBuilder.Append(s.Value);
                    break;
            }
        }

        return stringBuilder.ToString();
    }

    internal closed record CodeSnippetContent
    {
        internal record String(string Value) : CodeSnippetContent;

        internal record TypeName(GeneratedType Value) : CodeSnippetContent;

        internal record Identifier(GeneratedType Value) : CodeSnippetContent;
    }
}
