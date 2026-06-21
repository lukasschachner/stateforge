using Release.Tests.TestSupport;

namespace Release.Tests;

public sealed class PersistencePublicApiSnapshotTests
{
    [Fact]
    public void PersistencePublicApiMatchesApprovedSnapshot()
    {
        PublicApiSnapshotAssert.MatchesApproved(PackableProject.All.Single(p => string.Equals(p.Name, "Persistence", StringComparison.Ordinal)));
    }
}