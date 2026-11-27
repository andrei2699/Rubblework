using System.Text;
using Microsoft.CodeAnalysis.Text;
using Microsoft.OpenApi;

namespace Rubblework.OpenApi;

internal static class OpenApiReader
{
    internal static OpenApiDocument? Parse(
        SourceText sourceText,
        string path,
        CancellationToken cancellationToken
    )
    {
        using var stream = ToUtf8Stream(sourceText, cancellationToken);

        var extension = Path.GetExtension(path).TrimStart('.').ToLowerInvariant();
        var format = extension is "json" or "yaml" or "yml" ? extension : null;

        var readResult = OpenApiDocument.Load(stream, format: format, settings: null);

        return readResult.Document;
    }

    private static MemoryStream ToUtf8Stream(
        SourceText sourceText,
        CancellationToken cancellationToken
    )
    {
        var encoding = sourceText.Encoding ?? Encoding.UTF8;
        var stream = new MemoryStream();
        using var writer = new StreamWriter(stream, encoding, bufferSize: 1024, leaveOpen: true);

        sourceText.Write(writer, cancellationToken);
        writer.Flush();

        stream.Position = 0;
        return stream;
    }
}
