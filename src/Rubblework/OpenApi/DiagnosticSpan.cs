using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Rubblework.OpenApi;

internal readonly record struct DiagnosticSpan(string FilePath, int Start, int Length)
{
    internal Location ToLocation()
    {
        var span = new TextSpan(Start, Length);
        return Location.Create(FilePath, span, lineSpan: default);
    }

    internal static DiagnosticSpan FromLocation(Location location)
    {
        var lineSpan = location.GetLineSpan();
        var sourceSpan = location.SourceSpan;
        return new DiagnosticSpan(lineSpan.Path, sourceSpan.Start, sourceSpan.Length);
    }
}
