using Microsoft.OpenApi;
using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation;

internal static class PathsParser
{
    internal static void Parse(GenerationContext context, OpenApiPaths paths)
    {
        foreach (var keyValuePair in paths)
        {
            ParseMethod(context, keyValuePair.Key, keyValuePair.Value);
        }
    }

    private static void ParseMethod(
        GenerationContext context,
        string url,
        IOpenApiPathItem openApiPathItem
    )
    {
        if (openApiPathItem.Operations is null)
        {
            return;
        }

        foreach (var openApiOperation in openApiPathItem.Operations)
        {
            if (openApiOperation.Value.Responses is null)
            {
                continue;
            }

            // TODO: handle the case for missing operationId
            // TODO: handle the case for duplicate operationId
            var methodName = openApiOperation.Value.OperationId ?? "TODO";
            // TODO: handle the parameters (query, headers, etc.)

            var responses = ParseMethodResponses(
                context,
                methodName,
                openApiOperation.Value.Responses
            );

            context.AddMethod(new Method(methodName, openApiOperation.Key, url, [], responses));
        }
    }

    private static List<Response> ParseMethodResponses(
        GenerationContext context,
        string methodName,
        OpenApiResponses openApiResponses
    )
    {
        var responses = new List<Response>();
        foreach (var openApiResponse in openApiResponses)
        {
            if (openApiResponse.Value.Content is null)
            {
                continue;
            }

            foreach (var openApiMediaType in openApiResponse.Value.Content)
            {
                if (openApiMediaType.Value.Schema is null)
                {
                    continue;
                }

                // TODO: handle different types of content types
                var responseValue = context.GetOrCreateResponseValue(
                    methodName,
                    openApiMediaType.Value.Schema
                );
                responses.Add(new Response(openApiResponse.Key, responseValue));
            }
        }

        return responses;
    }
}
