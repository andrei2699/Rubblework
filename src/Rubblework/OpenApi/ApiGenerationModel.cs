namespace Rubblework.OpenApi;

internal sealed record ApiGenerationModel(
    string Namespace,
    string ClassName,
    string SpecPath,
    DiagnosticSpan Diagnostic
);
