using Release.Tests.TestSupport;

namespace Release.Tests;

public sealed class AspNetCorePublicApiSnapshotTests
{
    [Fact]
    public void AspNetCorePublicApiMatchesApprovedSnapshot()
    {
        PublicApiSnapshotAssert.MatchesApproved(PackableProject.All.Single(p => string.Equals(p.Name, "AspNetCore", StringComparison.Ordinal)));
    }
}
