namespace Rubblework.OpenAPI.Test;

public sealed partial class OpenApiGeneratorTests
{
    [Fact]
    public void GeneratedClientAttribute()
    {
        TestHelper.VerifySnapshot("");
    }

    [Fact]
    public void EmptyClientWithoutNamespace()
    {
        const string path = "TestData/Valid/Minimum/minimum-with-components.json";
        const string source = $"""
            using Rubblework;

            [GeneratedClient(Path = "{path}")]
            public partial class Client;
            """;

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void EmptyClientWithFileScopedNamespace()
    {
        const string path = "TestData/Valid/Minimum/minimum-with-paths.json";
        var source = GetSourceWithPathWithFileScopedNamespace(path);

        TestHelper.VerifySnapshot(path, source);
    }

    [Fact]
    public void EmptyClientWithFileBlockNamespace()
    {
        const string path = "TestData/Valid/Minimum/minimum-with-webhooks.json";
        const string source = $$"""
            using Rubblework;
            namespace UserSpace {

            [GeneratedClient(Path = "{{path}}")]
            public partial class Client;
            }
            """;

        TestHelper.VerifySnapshot(path, source);
    }

    private static string GetSourceWithPathWithFileScopedNamespace(string path)
    {
        return $"""
            using Rubblework;
            namespace UserSpace;

            [GeneratedClient(Path = "{path}")]
            public partial class Client;
            """;
    }
}
