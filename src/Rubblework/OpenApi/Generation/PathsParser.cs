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
            var operation = openApiOperation.Value;
            if (operation.Responses is null)
            {
                continue;
            }

            // TODO: handle the case for missing operationId
            // TODO: handle the case for duplicate operationId
            var methodName = operation.OperationId ?? "TODO";

            var requestBody = ParseMethodRequestBody(context, methodName, operation.RequestBody);

            // TODO: generate "raw" response as well to allow extracting of headers, should be parameterized
            var responses = ParseMethodResponses(context, methodName, operation.Responses);

            var pathParameters = ParsePathParameters(operation.Parameters, ParameterLocation.Path);
            var queryParameters = ParsePathParameters(
                operation.Parameters,
                ParameterLocation.Query
            );
            var headers = ParsePathParameters(operation.Parameters, ParameterLocation.Header);

            context.AddMethod(
                new Method(
                    Name: methodName,
                    Verb: openApiOperation.Key,
                    Url: url,
                    RequestBody: requestBody,
                    PathParameters: pathParameters,
                    QueryParameters: queryParameters,
                    Headers: headers,
                    Responses: responses
                )
            );
        }
    }

    private static List<Parameter> ParsePathParameters(
        IList<IOpenApiParameter>? parameters,
        ParameterLocation? parameterLocation
    )
    {
        if (parameters is null)
        {
            return [];
        }

        return
        [
            .. parameters
                .Where(p => p.Schema is not null)
                .Where(p => p.In == parameterLocation)
                .Select(parameter =>
                {
                    // TODO: handle missing name
                    // TODO: handle nullable
                    var name = parameter.Name ?? "TODO";
                    var type = GenerationContext.GetParameterType(parameter.Schema!);
                    return new Parameter(name, type, !parameter.Required);
                }),
        ];
    }

    private static StringOrRecord? ParseMethodRequestBody(
        GenerationContext context,
        string methodName,
        IOpenApiRequestBody? requestBody
    )
    {
        if (requestBody?.Content is null)
        {
            return null;
        }

        foreach (var openApiMediaType in requestBody.Content)
        {
            if (openApiMediaType.Value.Schema is null)
            {
                continue;
            }

            // TODO: handle different types of content types
            return context.GetOrCreateResponseValue(methodName, openApiMediaType.Value.Schema);
        }

        return null;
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
