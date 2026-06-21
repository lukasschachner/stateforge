using Release.Tests.TestSupport;

namespace Release.Tests;

public sealed class OpenTelemetryPublicApiSnapshotTests
{
    [Fact]
    public void OpenTelemetryPublicApiMatchesApprovedSnapshot()
    {
        PublicApiSnapshotAssert.MatchesApproved(PackableProject.All.Single(p => string.Equals(p.Name, "OpenTelemetry", StringComparison.Ordinal)));
    }
}