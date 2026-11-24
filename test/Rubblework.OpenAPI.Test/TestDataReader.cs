namespace Rubblework.OpenAPI.Test;

internal static class TestDataReader
{
    public static Stream ReadStream(string path)
    {
        return File.Open(path, FileMode.Open, FileAccess.Read);
    }
}
