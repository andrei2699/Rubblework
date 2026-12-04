namespace Rubblework.OpenApi.Generation.Context;

internal closed record GeneratedType(bool IsNullable)
{
    public abstract string GetTypeName();
}
