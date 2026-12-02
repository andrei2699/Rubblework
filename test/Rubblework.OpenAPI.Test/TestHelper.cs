using Basic.Reference.Assemblies;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Rubblework.OpenApi;

namespace Rubblework.OpenAPI.Test;

public static class TestHelper
{
    public static void VerifySnapshot(string source)
    {
        VerifySnapshot("", source);
    }

    public static void VerifySnapshot(string specPath, string source)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(source);

        var compilation = CSharpCompilation.Create(
            assemblyName: "Tests",
            syntaxTrees: [syntaxTree],
            references: Net100.References.All,
            options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );

        var generator = new OpenApiGenerator();

        GeneratorDriver driver = CSharpGeneratorDriver.Create(generator);

        if (!string.IsNullOrEmpty(specPath))
        {
            var additionalText = new TestAdditionalText(specPath, File.ReadAllText(specPath));

            driver = driver.AddAdditionalTexts([additionalText]);
        }

        driver = driver.RunGeneratorsAndUpdateCompilation(
            compilation,
            out var updatedCompilation,
            out var generatorDiagnostics
        );

        var exceptions = driver
            .GetRunResult()
            .Results.Select(r => r.Exception)
            .Where(e => e is not null)
            .ToList();

        if (exceptions.Count > 0)
        {
            throw new AggregateException("Generator threw exception(s)", exceptions!);
        }

        var genErrors = generatorDiagnostics
            .Where(d => d.Severity == DiagnosticSeverity.Error)
            .ToList();

        var compilationErrors = updatedCompilation
            .GetDiagnostics()
            .Where(d => d.Severity == DiagnosticSeverity.Error)
            .ToList();

        if (genErrors.Count > 0 || compilationErrors.Count > 0)
        {
            var details = string.Join(
                Environment.NewLine,
                genErrors
                    .Concat(compilationErrors)
                    .Select(d => $"{d.Id} at {d.Location.GetLineSpan()}: {d.GetMessage()}")
            );

            throw new InvalidOperationException(
                $"Diagnostics found:{Environment.NewLine}{details}"
            );
        }

        var textResult = driver
            .GetRunResult()
            .Results.SelectMany(r => r.GeneratedSources)
            .Select(s => $"""
                {s.HintName}
                {s.SourceText}
                """
            )
            .Aggregate(
                (current, acc) =>
                    current + Environment.NewLine + "-----" + Environment.NewLine + acc
            );
        if (!textResult.EndsWith(Environment.NewLine))
        {
            textResult += Environment.NewLine;
        }

        var subFolder = DetermineSnapshotSubFolder(specPath);
        var discriminator = string.IsNullOrWhiteSpace(specPath)
            ? null
            : Path.GetFileNameWithoutExtension(specPath);

        textResult.ShouldMatchSnapshot(builder =>
        {
            builder.SubFolder(subFolder);

            if (!string.IsNullOrEmpty(discriminator))
            {
                builder.WithDiscriminator(discriminator);
            }
        });
    }

    private static string DetermineSnapshotSubFolder(string specPath)
    {
        const string defaultSubFolder = "Snapshots";
        if (string.IsNullOrWhiteSpace(specPath))
        {
            return defaultSubFolder;
        }

        var directory = Path.GetDirectoryName(specPath);
        if (string.IsNullOrEmpty(directory))
        {
            return defaultSubFolder;
        }

        var relativePath = Path.GetRelativePath("TestData", directory);
        if (relativePath == "." || relativePath.StartsWith(".."))
        {
            return Path.Combine(defaultSubFolder, directory);
        }

        return Path.Combine(defaultSubFolder, relativePath);
    }

    public static string GetSourceWithPathWithFileScopedNamespace(string path)
    {
        return $"""
            using Rubblework;
            namespace UserSpace;

            [GeneratedClient(Path = "{path}")]
            public partial class Client;
            """;
    }
}
