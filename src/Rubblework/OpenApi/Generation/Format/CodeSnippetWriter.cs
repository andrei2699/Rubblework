using System.Text;

namespace Rubblework.OpenApi.Generation.Format;

internal sealed class CodeSnippetWriter(string userGeneratedClassName)
{
    public string Write(CodeSnippet snippet)
    {
        var stringBuilder = new StringBuilder();

        foreach (var content in snippet.Contents)
        {
            switch (content)
            {
                case CodeSnippet.CodeSnippetContent.Identifier identifier:
                    stringBuilder.Append(identifier.Value);
                    break;
                case CodeSnippet.CodeSnippetContent.String s:
                    stringBuilder.Append(s.Value);
                    break;
            }
        }

        return stringBuilder.ToString();
    }
}
