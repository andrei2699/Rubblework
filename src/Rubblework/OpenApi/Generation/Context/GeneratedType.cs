namespace Rubblework.OpenApi.Generation.Context;

// TODO: handle enums and special values in the enums

internal closed record GeneratedType(bool IsNullable)
{
    public abstract string GetTypeName();
}
