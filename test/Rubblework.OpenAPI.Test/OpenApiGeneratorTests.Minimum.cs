namespace Rubblework.OpenAPI.Test;

public sealed class MinimumOpenApiGeneratorTests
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
        var source = TestHelper.GetSourceWithPathWithFileScopedNamespace(path);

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
}
