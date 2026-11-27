using Shouldly;
using Shouldly.Configuration;

namespace Rubblework.OpenAPI.Test;

public static class SnapshotExtensions
{
    public static void ShouldMatchSnapshot(
        this string actual,
        Action<ShouldMatchConfigurationBuilder>? configureOptions = null,
        string? customMessage = null
    )
    {
        actual.ShouldMatchApproved(
            builder =>
            {
                builder.SubFolder("Snapshots").UseCallerLocation();

                configureOptions?.Invoke(builder);
            },
            customMessage
        );
    }
}
