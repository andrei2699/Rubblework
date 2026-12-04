using System.Net;
using System.Text;
using Rubblework.OpenApi.Generation.Format;
using Rubblework.Utils;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Method(
    string Name,
    HttpMethod Verb,
    string Url,
    GeneratedTypeReference? RequestBody,
    List<Parameter> PathParameters,
    List<Parameter> QueryParameters,
    List<Parameter> Headers,
    List<Response> Responses,
    string? DeprecatedMessage
) : ICodeFormatter
{
    private const string RequestBodyParameterName = "__requestBody__";

    public List<GeneratedTypeReference> GetAllGeneratedTypes()
    {
        var types = new List<GeneratedTypeReference>();

        if (RequestBody is not null)
        {
            types.Add(RequestBody);
        }

        types.AddRange(PathParameters.Select(p => p.TypeReference));
        types.AddRange(QueryParameters.Select(p => p.TypeReference));
        types.AddRange(Headers.Select(p => p.TypeReference));
        types.AddRange(Responses.Select(r => r.Reference));

        var unionResponse = GetResponseUnion();
        if (unionResponse is not null)
        {
            types.Add(GeneratedTypeReference.FromResolved(unionResponse));
        }

        return types;
    }

    public CodeSnippet Format(Dictionary<string, GeneratedType> context, GeneratedType? ownerType)
    {
        var methodParameters = PathParameters
            .Concat(QueryParameters)
            .Concat(GetRequestBodyAsParameterList())
            .Concat(Headers)
            .OrderBy(p => p.DefaultValue is not null);

        var parametersString = CodeSnippet.Join(
            ", ",
            methodParameters
                .Select(p => p.Format(context, null))
                .Concat([
                    CodeSnippet.FromString(
                        "global::System.Threading.CancellationToken token = default"
                    ),
                ])
        );

        var requestMessageCustomizations = $"""
               {AddHeaders()}
               {AddRequestBody(context)}
            """.Trim();

        var obsoleteAttribute = GenerationUtils.GetObsoleteAttribute(DeprecatedMessage, null);
        var deprecatedMessage = obsoleteAttribute is not null
            ? CodeSnippet.FromStringNewLine(obsoleteAttribute)
            : CodeSnippet.FromString("");

        return deprecatedMessage
            .WithString("public async ")
            .WithSnippet(GetReturnValue(context))
            .WithString(" ")
            .WithIdentifier(Name)
            .WithString("(")
            .WithSnippet(parametersString)
            .WithStringNewLine(")")
            .WithStringNewLine(
                $$"""
                {
                    {{AddUrlWithQueryParameters()}}
                    using var requestMessage = new global::System.Net.Http.HttpRequestMessage(global::System.Net.Http.HttpMethod.{{GetHttpMethod()}}, url);
                    {{requestMessageCustomizations}}

                    var response = await _client.SendAsync(requestMessage, cancellationToken: token);

                """
            )
            .WithSnippet(GetResponses(context))
            .WithString("}");
    }

    private string AddHeaders()
    {
        var stringBuilder = new StringBuilder();

        foreach (var header in Headers)
        {
            var normalizedName = header.GetNormalizedName();
            stringBuilder.AppendLine(
                $$"""
                if ({{normalizedName}} is not null)
                {
                    requestMessage.Headers.Add("{{header.Name}}", {{normalizedName}}.ToString());
                }
                """
            );
        }

        return stringBuilder.ToString();
    }

    private string AddUrlWithQueryParameters()
    {
        var url = PathParameters.Count == 0 ? $"\"{Url}\"" : $"$\"{Url}\"";

        var queryParameters = new StringBuilder();
        foreach (var queryParameter in QueryParameters)
        {
            var normalizedName = queryParameter.GetNormalizedName();

            queryParameters.AppendLine(
                $$"""
                   if ({{normalizedName}} is not null)
                   {
                       query["{{queryParameter.Name}}"] = {{normalizedName}}.ToString();
                   }
                """
            );
        }

        return QueryParameters.Count > 0
            ? $$"""
                   var query = global::System.Web.HttpUtility.ParseQueryString(string.Empty);
                   {{queryParameters}}
                   
                   var queryString = query.ToString();
                   if (queryString.Length > 0)
                   {
                       queryString = $"?{queryString}";
                   }
                   var url = {{url}} + queryString;
                """
            : $"""
                    var url = {url};

                """;
    }

    private string AddRequestBody(Dictionary<string, GeneratedType> context)
    {
        if (RequestBody is null)
        {
            return "";
        }

        var type = context[RequestBody.Name];

        return type switch
        {
            Record or Array or Dictionary or Union or Primitive { Name: "object" } => $"""
                requestMessage.Content = new global::System.Net.Http.StringContent(
                       global::System.Text.Json.JsonSerializer.Serialize({RequestBodyParameterName}),
                       global::System.Text.Encoding.UTF8,
                       "application/json"
                       );
                """,
            Primitive =>
                $"requestMessage.Content = new global::System.Net.Http.StringContent({RequestBodyParameterName});",
            VoidType or null => "",
        };
    }

    private List<Parameter> GetRequestBodyAsParameterList()
    {
        if (RequestBody is null)
        {
            return [];
        }

        return [new Parameter(RequestBodyParameterName, RequestBody, false, null, null)];
    }

    private string GetHttpMethod()
    {
        return Verb.Method.ToLowerInvariant().CapitalizeFirstLetter();
    }

    private CodeSnippet GetReturnValue(Dictionary<string, GeneratedType> context)
    {
        var resolvedResponses = Responses.Select(r => context[r.Reference.Name]).ToList();

        var countOfVoidTypes = resolvedResponses.Count(r => r is VoidType);

        if (Responses.Count == 0 || countOfVoidTypes == Responses.Count)
        {
            return CodeSnippet.FromString("global::System.Threading.Tasks.Task");
        }

        var shouldBeNullable = Responses.Count > 1 && countOfVoidTypes >= 1;

        var responseUnion = GetResponseUnion();
        var responseType = responseUnion ?? resolvedResponses.First(r => r is not VoidType);

        responseType = responseType with
        {
            IsNullable = responseType.IsNullable || shouldBeNullable,
        };

        return CodeSnippet
            .FromString("global::System.Threading.Tasks.Task<")
            .WithTypeReference(responseType)
            .WithString(">");
    }

    private Union? GetResponseUnion()
    {
        var responseTypes = Responses
            .Select(r => r.Reference)
            .Where(r => r is GeneratedTypeReference.ResolvedType { Type: not VoidType })
            .ToList();

        return responseTypes.Count <= 1
            ? null
            : new Union($"{Name}_Union_Response", false, responseTypes);
    }

    private CodeSnippet GetResponses(Dictionary<string, GeneratedType> context)
    {
        if (Responses.Count == 0)
        {
            return CodeSnippet.FromStringNewLine("response.EnsureSuccessStatusCode();");
        }

        var codeSnippet = CodeSnippet.FromString("");

        foreach (var response in Responses.Where(r => r.StatusCode != "default"))
        {
            codeSnippet = UpdateGeneratedResponseCode(context, response, codeSnippet);
        }

        codeSnippet = codeSnippet.WithNewLine();

        var defaultResponse = Responses.FirstOrDefault(r => r.StatusCode == "default");
        if (defaultResponse is not null)
        {
            codeSnippet = UpdateGeneratedResponseCode(context, defaultResponse, codeSnippet);
        }
        else
        {
            // TODO: should configure if we throw error or just use response.EnsureSuccessStatusCode(); for the unhandled cases
            codeSnippet = codeSnippet
                .WithStringNewLine(
                    $"  throw new global::System.ArgumentException(\"Unexpected response\", \"{Verb}\");"
                )
                .WithNewLine();
        }

        return codeSnippet;
    }

    private CodeSnippet UpdateGeneratedResponseCode(
        Dictionary<string, GeneratedType> context,
        Response response,
        CodeSnippet codeSnippet
    )
    {
        var ifExpression = GenerateStatusCodeExpression(response.StatusCode);

        var resolvedType = context[response.Reference.Name];

        if (resolvedType is not VoidType)
        {
            return codeSnippet
                .WithString(
                    $$"""
                        if ({{ifExpression}})
                        {
                            var responseStream = await response.Content.ReadAsStreamAsync(token);

                            var r = await global::System.Text.Json.JsonSerializer.DeserializeAsync<
                    """
                )
                .WithTypeReference(resolvedType)
                .WithStringNewLine(
                    """
                    >(responseStream, cancellationToken: token);
                            return r; 
                        }
                    """
                );
        }

        var isMultiResponse = Responses.Select(r => r.Reference.Name).Distinct().Count() > 1;

        return codeSnippet.WithStringNewLine(
            isMultiResponse
                ? $$"""
                    if ({{ifExpression}})
                    {
                        return null;
                    }
                """
                : $$"""
                    if ({{ifExpression}})
                    {
                        return;
                    }
                """
        );
    }

    private static string GenerateStatusCodeExpression(string statusCodePattern)
    {
        if (Enum.TryParse<HttpStatusCode>(statusCodePattern, out var statusCode))
        {
            return $"(int)response.StatusCode == {(int)statusCode}";
        }

        if (statusCodePattern == "default")
        {
            return "true";
        }

        if (statusCodePattern.ToUpperInvariant().EndsWith("XX"))
        {
            var statusCodeRange = int.Parse(
                statusCodePattern.ToUpperInvariant().Replace("XX", "00")
            );

            return $"(int)response.StatusCode >= {statusCodeRange} && (int)response.StatusCode <= {statusCodeRange + 99}";
        }

        throw new NotImplementedException("Pattern not supported");
    }
}
