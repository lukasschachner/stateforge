using Release.Tests.TestSupport;

namespace Release.Tests;

public sealed class EntityFrameworkCorePublicApiSnapshotTests
{
    [Fact]
    public void EntityFrameworkCorePublicApiMatchesApprovedSnapshot()
    {
        PublicApiSnapshotAssert.MatchesApproved(PackableProject.All.Single(p => string.Equals(p.Name, "Persistence.EntityFrameworkCore", StringComparison.Ordinal)));
    }
}
