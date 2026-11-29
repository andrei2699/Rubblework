using System.Net;
using System.Text;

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
                $"requestMessage.Headers.Add(\"{header.Name}\", {header.Name});"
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
            Record or Array =>
                $"requestMessage.Content = new global::System.Net.Http.StringContent(global::System.Text.Json.JsonSerializer.Serialize({RequestBodyParameterName}));",
            Primitive =>
                $"requestMessage.Content = new global::System.Net.Http.StringContent({RequestBodyParameterName});",
            null => "",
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
        var verbMethod = Verb.Method;
        return char.ToUpperInvariant(verbMethod[0]) + verbMethod.Substring(1).ToLowerInvariant();
    }

    private string GetReturnValue()
    {
        return Responses.Count == 0
            ? "global::System.Threading.Tasks.Task"
            :
            // TODO: compute the return value union
            $"global::System.Threading.Tasks.Task<{Responses.First().Value.GetTypeName()}>";
    }

    private string GetResponses()
    {
        var stringBuilder = new StringBuilder();
        // TODO: handle patterns of response codes

        if (Responses.Count == 0)
        {
            stringBuilder.AppendLine("response.EnsureSuccessStatusCode();");
            return stringBuilder.ToString();
        }

        foreach (var response in Responses)
        {
            if (Enum.TryParse<HttpStatusCode>(response.StatusCode, out var statusCode))
            {
                // TODO: deserialize to the correct return value

                stringBuilder.AppendLine(
                    $$"""
                    if ((int)response.StatusCode == {{(int)statusCode}})
                    {
                        var responseStream = await response.Content.ReadAsStreamAsync();

                        var r = await global::System.Text.Json.JsonSerializer.DeserializeAsync<{{response.Value.GetTypeName()}}>(responseStream, cancellationToken: token);
                        return r; 
                    }
                    """
                );
            }
            else
            {
                throw new NotImplementedException("Should see to support patterns");
            }
        }

        stringBuilder.AppendLine();
        stringBuilder.AppendLine(
            $"throw new global::System.ArgumentException(\"Unexpected response\", \"{Verb}\");"
        );

        return stringBuilder.ToString();
    }
}
