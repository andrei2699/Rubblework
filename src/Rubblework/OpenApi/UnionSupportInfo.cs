namespace Rubblework.OpenApi;

internal readonly record struct UnionSupportInfo(
    bool NeedsIUnionPolyfill,
    bool NeedsUnionAttributePolyfill
);
