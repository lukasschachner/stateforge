using Release.Tests.TestSupport;

namespace Release.Tests;

public sealed class DependencyInjectionPublicApiSnapshotTests
{
    [Fact]
    public void DependencyInjectionPublicApiMatchesApprovedSnapshot()
    {
        PublicApiSnapshotAssert.MatchesApproved(PackableProject.All.Single(p => string.Equals(p.Name, "DependencyInjection", StringComparison.Ordinal)));
    }
}
