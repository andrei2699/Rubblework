using Microsoft.OpenApi;

namespace Rubblework.OpenApi;

internal static class ClientGenerator
{
    internal static string Generate(ApiGenerationModel model, OpenApiDocument openApiDocument)
    {
        var namespaceDeclaration = string.IsNullOrWhiteSpace(model.Namespace)
            ? string.Empty
            : $"namespace {model.Namespace};\n";

        return $$"""
               using System.Net.Http;

               {{namespaceDeclaration}}
               partial class {{model.ClassName}}
               {
                 public {{model.ClassName}}(HttpClient httpClient) {}
               }
            """;
    }
}
