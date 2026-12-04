using Microsoft.OpenApi;
using Rubblework.OpenApi.Generation.Context;
using Rubblework.Utils;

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

            var httpMethod = openApiOperation.Key;
            var methodName = GetMethodName(url, httpMethod, operation);
            var deprecatedMessage = operation.Deprecated ? operation.Description ?? "" : null;
            var requestBody = ParseMethodRequestBody(context, methodName, operation.RequestBody);

            // TODO: generate "raw" response as well to allow extracting of headers, should be parameterized
            var responses = ParseMethodResponses(context, methodName, operation.Responses);

            var pathParameters = ParsePathParameters(
                context,
                methodName,
                operation.Parameters,
                ParameterLocation.Path
            );
            var queryParameters = ParsePathParameters(
                context,
                methodName,
                operation.Parameters,
                ParameterLocation.Query
            );
            var headers = ParsePathParameters(
                context,
                methodName,
                operation.Parameters,
                ParameterLocation.Header
            );

            context.AddMethod(
                new Method(
                    Name: methodName,
                    Verb: httpMethod,
                    Url: url,
                    RequestBody: requestBody,
                    PathParameters: pathParameters,
                    QueryParameters: queryParameters,
                    Headers: headers,
                    Responses: responses,
                    DeprecatedMessage: deprecatedMessage
                )
            );
        }
    }

    private static string GetMethodName(
        string url,
        HttpMethod httpMethod,
        OpenApiOperation operation
    )
    {
        if (!string.IsNullOrWhiteSpace(operation.OperationId))
        {
            return operation.OperationId!;
        }

        var name = url;

        if (name.StartsWith("/"))
        {
            name = name.Substring(1);
        }

        name = name.Replace('/', '_').Replace("{", "").Replace("}", "");

        var method = httpMethod.Method.ToLowerInvariant().CapitalizeFirstLetter();
        name = $"{method}_{name}";

        return name;
    }

    private static List<Parameter> ParsePathParameters(
        GenerationContext context,
        string methodName,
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
                .Select(
                    (parameter, index) =>
                    {
                        var name = parameter.Name ?? $"{methodName}_{index}";
                        var typeReference = context.GetOrGenerateTypeReference(
                            name,
                            parameter.Schema!
                        );

                        // TODO: handle deprecated parameters and create new methods and mark the old ones as obsolete
                        return new Parameter(
                            name,
                            typeReference,
                            !parameter.Required,
                            parameter.Schema!.Default,
                            null,
                            parameterLocation == ParameterLocation.Query
                                ? GetQueryParameterStyle(parameter.Style)
                                : null,
                            parameter.Explode
                        );
                    }
                ),
        ];
    }

    private static QueryParameterStyle GetQueryParameterStyle(ParameterStyle? style)
    {
        return style switch
        {
            null or ParameterStyle.Form => QueryParameterStyle.Form,
            ParameterStyle.SpaceDelimited => QueryParameterStyle.SpaceDelimited,
            ParameterStyle.PipeDelimited => QueryParameterStyle.PipeDelimited,
            _ => throw new InvalidOperationException(
                $"Unsupported query parameter style '{style}'."
            ),
        };
    }

    private static GeneratedTypeReference? ParseMethodRequestBody(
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
            return context.GetOrGenerateTypeReference(
                $"{methodName}Request",
                openApiMediaType.Value.Schema
            );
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
                responses.Add(
                    new Response(
                        openApiResponse.Key,
                        GeneratedTypeReference.FromResolved(new VoidType())
                    )
                );
                continue;
            }

            foreach (var openApiMediaType in openApiResponse.Value.Content)
            {
                if (openApiMediaType.Value.Schema is null)
                {
                    continue;
                }

                // TODO: handle different types of content types
                var responseValue = context.GetOrGenerateTypeReference(
                    $"{methodName}_{openApiResponse.Key}_Response",
                    openApiMediaType.Value.Schema
                );
                responses.Add(new Response(openApiResponse.Key, responseValue));
            }
        }

        return responses;
    }
}
