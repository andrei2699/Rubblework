namespace Rubblework.OpenApi.Generation.Format;

internal class CodeSnippet
{
    public List<CodeSnippetContent> Contents { get; } = [];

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

    public static CodeSnippet FromIdentifier(string identifier)
    {
        var codeSnippet = new CodeSnippet();
        codeSnippet.Contents.Add(new CodeSnippetContent.Identifier(identifier));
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

    public CodeSnippet WithIdentifier(string identifier)
    {
        Contents.Add(new CodeSnippetContent.Identifier(identifier));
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

    internal closed record CodeSnippetContent
    {
        internal record String(string Value) : CodeSnippetContent;

        internal record Identifier(string Value) : CodeSnippetContent;
    }
}
