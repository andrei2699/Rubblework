using Microsoft.OpenApi;
using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation;

internal static class ClientGenerator
{
    internal static string Generate(ApiGenerationModel model, OpenApiDocument openApiDocument)
    {
        var namespaceDeclaration = string.IsNullOrWhiteSpace(model.Namespace)
            ? string.Empty
            : $"namespace {model.Namespace};\n";

        var context = GenerateContext(openApiDocument);

        return $$"""
               using System;
               using System.Net;
               using System.Net.Http;
               using System.Text.Json;
               using System.Threading;
               using System.Threading.Tasks;

               {{namespaceDeclaration}}

               partial class {{model.ClassName}}
               {
                   private readonly HttpClient _client;
               
                   public {{model.ClassName}}(HttpClient client) 
                   {
                       _client = client;
                   }
                   
                   {{context.FormatMethods()}}
               }
               
               {{context.FormatRecords()}}
            """;
    }

    // TODO: do a pass and collect methods and their classes, after that generate the final string
    private static GenerationContext GenerateContext(OpenApiDocument openApiDocument)
    {
        var context = new GenerationContext();

        if (openApiDocument.Components is not null)
        {
            ComponentsParser.Parse(context, openApiDocument.Components);
        }

        PathsParser.Parse(context, openApiDocument.Paths);

        return context;
    }
}
