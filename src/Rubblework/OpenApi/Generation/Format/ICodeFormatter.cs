using Rubblework.OpenApi.Generation.Context;

namespace Rubblework.OpenApi.Generation.Format;

internal interface ICodeFormatter
{
    CodeSnippet Format(IGeneratedTypeLookup context, GeneratedType? ownerType);
}
