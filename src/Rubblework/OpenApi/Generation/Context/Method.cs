using System.Net;
using System.Text;
using Rubblework.Utils;

namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Method(
    string Name,
    HttpMethod Verb,
    string Url,
    GeneratedType? RequestBody,
    List<Parameter> PathParameters,
    List<Parameter> QueryParameters,
    List<Parameter> Headers,
    List<Response> Responses
) : IGenerationElement
{
    private const string RequestBodyParameterName = "__requestBody__";

    public List<GeneratedType> GetAllGeneratedTypes()
    {
        var types = new List<GeneratedType>();

        if (RequestBody is not null)
        {
            types.Add(RequestBody.Value);
        }

        types.AddRange(PathParameters.Select(p => p.Type));
        types.AddRange(QueryParameters.Select(p => p.Type));
        types.AddRange(Headers.Select(p => p.Type));
        types.AddRange(Responses.Select(r => r.Value));

        var unionResponse = GetResponseUnion();
        if (unionResponse is not null)
        {
            types.Add(unionResponse);
        }

        return types;
    }

    public string Format()
    {
        var parametersString = string.Join(
            ", ",
            PathParameters
                .Select(p => p.Format())
                .Concat(QueryParameters.Select(p => p.Format()))
                .Concat(GetRequestBodyAsParameterList())
                .Concat(Headers.Select(p => p.Format()))
                .Concat(["global::System.Threading.CancellationToken token = default"])
        );

        var url = PathParameters.Count == 0 ? $"\"{Url}\"" : $"$\"{Url}\"";

        var requestMessageCustomizations = $"""
               {AddHeaders()}
               {AddRequestBody()}
            """.Trim();

        return $$"""
            public async {{GetReturnValue()}} {{Name}}({{parametersString}})
            {
               using var requestMessage = new global::System.Net.Http.HttpRequestMessage(global::System.Net.Http.HttpMethod.{{GetHttpMethod()}}, {{url}});
               {{requestMessageCustomizations}}

               var response = await _client.SendAsync(requestMessage, cancellationToken: token);
                  
               {{GetResponses()}}
            }
            """;
    }

    private string AddHeaders()
    {
        var stringBuilder = new StringBuilder();

        foreach (var header in Headers)
        {
            stringBuilder.AppendLine(
                $"requestMessage.Headers.Add(\"{header.Name}\", {header.GetNormalizedName()}.ToString());"
            );
        }

        return stringBuilder.ToString();
    }

    private string AddRequestBody()
    {
        if (RequestBody is null)
        {
            return "";
        }

        return RequestBody switch
        {
            Record or Array or Union => $"""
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

    private List<string> GetRequestBodyAsParameterList()
    {
        if (RequestBody is null)
        {
            return [];
        }

        return [new Parameter(RequestBodyParameterName, RequestBody.Value, false).Format()];
    }

    private string GetHttpMethod()
    {
        return Verb.Method.ToLowerInvariant().CapitalizeFirstLetter();
    }

    private string GetReturnValue()
    {
        var countOfVoidTypes = Responses.Count(r => r.Value is VoidType);

        if (Responses.Count == 0 || countOfVoidTypes == Responses.Count)
        {
            return "global::System.Threading.Tasks.Task";
        }

        var shouldBeNullable = Responses.Count > 1 && countOfVoidTypes >= 1;

        var responseUnion = GetResponseUnion();
        var responseType = responseUnion is null
            ? Responses.First(r => r.Value is not VoidType).Value.GetTypeName()
            : responseUnion.Name;

        responseType = shouldBeNullable ? $"{responseType}?" : responseType;

        return $"global::System.Threading.Tasks.Task<{responseType}>";
    }

    private Union? GetResponseUnion()
    {
        var responseTypes = Responses.Select(r => r.Value).Where(r => r is not VoidType).ToList();

        return responseTypes.Count <= 1 ? null : new Union($"{Name}_Union_Response", responseTypes);
    }

    private string GetResponses()
    {
        var stringBuilder = new StringBuilder();

        if (Responses.Count == 0)
        {
            stringBuilder.AppendLine("response.EnsureSuccessStatusCode();");
            return stringBuilder.ToString();
        }

        foreach (var response in Responses.Where(r => r.StatusCode != "default"))
        {
            UpdateGeneratedResponseCode(response, stringBuilder);
        }

        stringBuilder.AppendLine();

        var defaultResponse = Responses.FirstOrDefault(r => r.StatusCode == "default");
        if (defaultResponse is not null)
        {
            UpdateGeneratedResponseCode(defaultResponse, stringBuilder);
        }
        else
        {
            // TODO: should configure if we throw error or just use response.EnsureSuccessStatusCode(); for the unhandled cases
            stringBuilder.AppendLine(
                $"throw new global::System.ArgumentException(\"Unexpected response\", \"{Verb}\");"
            );
        }

        return stringBuilder.ToString();
    }

    private void UpdateGeneratedResponseCode(Response response, StringBuilder stringBuilder)
    {
        var ifExpression = GenerateStatusCodeExpression(response.StatusCode);

        if (response.Value is VoidType)
        {
            var isMultiResponse =
                Responses.Select(r => r.Value.GetTypeName()).Distinct().Count() > 1;

            stringBuilder.AppendLine(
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
        else
        {
            stringBuilder.AppendLine(
                $$"""
                if ({{ifExpression}})
                {
                    var responseStream = await response.Content.ReadAsStreamAsync();

                    var r = await global::System.Text.Json.JsonSerializer.DeserializeAsync<{{response.Value.GetTypeName()}}>(responseStream, cancellationToken: token);
                    return r; 
                }
                """
            );
        }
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
