namespace Rubblework.OpenApi.Generation.Context;

internal sealed record Method(
    string Name,
    HttpMethod Verb,
    string Url,
    List<Parameter> PathParameters,
    List<Parameter> QueryParameters,
    List<Parameter> Headers,
    List<Response> Response
) : IGenerationElement
{
    public string Format()
    {
        var responseType = "int";
        var parametersString = string.Join(
            ", ",
            PathParameters
                .Select(p => p.Format())
                .Concat(QueryParameters.Select(p => p.Format()))
                .Concat(Headers.Select(p => p.Format()))
                .Concat(["CancellationToken token = default"])
        );

        var url = PathParameters.Count == 0 ? $"\"{Url}\"" : $"$\"{Url}\"";

        // TODO: handle the response type
        // TODO: handle the void case
        // TODO: handle parameters
        // TODO: handle all the status code, including patterns
        // TODO: extract the common json extraction in common method

        return $$"""
            public async Task<{{responseType}}> {{Name}}({{parametersString}})
            {
               using var requestMessage = new HttpRequestMessage(HttpMethod.{{GetHttpMethod()}}, {{url}});
               
               {{AddHeaders()}}
               
               var response = await _client.SendAsync(requestMessage, cancellationToken: token);
                  
               if (response.StatusCode == HttpStatusCode.OK)
               {
                   var responseStream = await response.Content.ReadAsStreamAsync();

                   return await JsonSerializer.DeserializeAsync<int>(responseStream, cancellationToken: token);
               }
               throw new ArgumentException("Unexpected response", "{{Verb}}");
            }
            """;
    }

    private string AddHeaders()
    {
        //  requestMessage.Headers.Add(name, value);
        return "";
    }

    private string GetHttpMethod()
    {
        var verbMethod = Verb.Method;
        return char.ToUpperInvariant(verbMethod[0]) + verbMethod.Substring(1).ToLowerInvariant();
    }
}
