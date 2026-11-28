using System.Collections.Immutable;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using Rubblework.OpenApi.Generation;

namespace Rubblework.OpenApi;

[Generator]
public sealed class OpenApiGenerator : IIncrementalGenerator
{
    private static readonly DiagnosticDescriptor MissingSpecFileRule = new(
        id: "RW0001",
        title: "OpenAPI spec file not found",
        messageFormat: "Could not find OpenAPI spec '{0}' in configured folder '{1}'",
        category: "OpenApiGenerator",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true
    );

    private static readonly DiagnosticDescriptor MalformedSpecFileRule = new(
        id: "RW0002",
        title: "Malformed OpenAPI spec file",
        messageFormat: "OpenAPI spec '{0}' is invalid or malformed: {1}",
        category: "OpenApiGenerator",
        defaultSeverity: DiagnosticSeverity.Error,
        isEnabledByDefault: true
    );

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        context.RegisterPostInitializationOutput(static postInitializationContext =>
        {
            postInitializationContext.AddEmbeddedAttributeDefinition();
            postInitializationContext.AddSource(
                "GeneratedClientAttribute.g.cs",
                SourceText.From(
                    """
                    using System;
                    using Microsoft.CodeAnalysis;

                    namespace Rubblework
                    {
                        [global::Microsoft.CodeAnalysis.EmbeddedAttribute]
                        internal sealed class GeneratedClientAttribute : Attribute
                        {
                            public required string Path { get; set; }
                        }
                    }
                    """,
                    Encoding.UTF8
                )
            );
        });
        // TODO: read the openapi spec from build config
        // var folderOption = context.AnalyzerConfigOptionsProvider.Select(
        //     static (options, _) =>
        //         options.GlobalOptions.TryGetValue(
        //             "build_property.RubbleworkOpenApiFolder",
        //             out var folder
        //         ) && !string.IsNullOrWhiteSpace(folder)
        //             ? folder.Trim().Trim('/', '\\')
        //             : "OpenApiSpecs"
        // );

        var matchingSpecs = context.AdditionalTextsProvider.Where(IsValidSpecFile);

        var generatedClientModel = context.SyntaxProvider.ForAttributeWithMetadataName(
            "Rubblework.GeneratedClientAttribute",
            predicate: static (node, _) =>
                node is ClassDeclarationSyntax classDecl
                && classDecl.Modifiers.Any(m => m.IsKind(SyntaxKind.PartialKeyword)),
            transform: static (ctx, _) =>
            {
                var containingClass = (ClassDeclarationSyntax)ctx.TargetNode;
                var attrSyntax = ctx.TargetNode.Parent as AttributeSyntax;
                var spanLocation = (attrSyntax ?? (SyntaxNode)containingClass).GetLocation();

                var attrData = ctx.Attributes.FirstOrDefault(ad =>
                    ad.AttributeClass?.ToDisplayString() == "Rubblework.GeneratedClientAttribute"
                );

                var specPath = string.Empty;
                if (attrData is not null)
                {
                    foreach (var namedArg in attrData.NamedArguments)
                    {
                        if (namedArg is { Key: "Path", Value.Value: string s })
                        {
                            specPath = s;
                            break;
                        }
                    }
                }

                return new ApiGenerationModel(
                    Namespace: NamespaceFinder.GetNamespace(containingClass),
                    ClassName: containingClass.Identifier.Text,
                    SpecPath: specPath,
                    Diagnostic: DiagnosticSpan.FromLocation(spanLocation)
                );
            }
        );

        var pipeline = generatedClientModel.Combine(matchingSpecs.Collect());

        context.RegisterSourceOutput(pipeline, static (context, payload) =>
        {
            GenerateSourceCode(payload, context);
        });
    }

    private static void GenerateSourceCode(
        (ApiGenerationModel Left, ImmutableArray<AdditionalText> Right) payload,
        SourceProductionContext context
    )
    {
        var ct = context.CancellationToken;
        ct.ThrowIfCancellationRequested();
        var (model, specRefs) = payload;

        var matchedSpec = specRefs.FirstOrDefault(s => MatchesSpecPath(s.Path, model.SpecPath));

        if (matchedSpec == null)
        {
            // TODO: add test for this case
            context.ReportDiagnostic(
                Diagnostic.Create(
                    MissingSpecFileRule,
                    model.Diagnostic.ToLocation(),
                    model.SpecPath
                )
            );
            return;
        }

        var specFileText = matchedSpec.GetText(context.CancellationToken);
        if (specFileText is null)
        {
            // TODO: add test for this case
            context.ReportDiagnostic(
                Diagnostic.Create(
                    MissingSpecFileRule,
                    model.Diagnostic.ToLocation(),
                    model.SpecPath
                )
            );
            return;
        }

        ct.ThrowIfCancellationRequested();
        var openApiDocument = OpenApiReader.Parse(
            specFileText,
            matchedSpec.Path,
            context.CancellationToken
        );

        if (openApiDocument == null)
        {
            context.ReportDiagnostic(
                Diagnostic.Create(
                    MalformedSpecFileRule,
                    model.Diagnostic.ToLocation(),
                    model.SpecPath
                )
            );
            return;
        }

        var generatedText = SourceText.From(
            ClientGenerator.Generate(model, openApiDocument),
            Encoding.UTF8
        );

        context.AddSource($"{model.ClassName}_spec.g.cs", generatedText);
    }

    private static bool IsValidSpecFile(AdditionalText text)
    {
        return text.Path.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
            || text.Path.EndsWith(".yaml", StringComparison.OrdinalIgnoreCase)
            || text.Path.EndsWith(".yml", StringComparison.OrdinalIgnoreCase);
    }

    private static bool MatchesSpecPath(string specRefPath, string modelSpecPath)
    {
        if (string.IsNullOrWhiteSpace(modelSpecPath))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(specRefPath))
        {
            return false;
        }

        return specRefPath.Contains(modelSpecPath);
    }
}
