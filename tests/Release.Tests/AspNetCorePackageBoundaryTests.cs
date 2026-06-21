using Release.Tests.TestSupport;

namespace Release.Tests;

public sealed class AspNetCorePackageBoundaryTests
{
    [Fact]
    public void AspNetCoreDependsOnCoreAndSharedFrameworkOnly()
    {
        var project = PackableProject.All.Single(p => string.Equals(p.Name, "AspNetCore", StringComparison.Ordinal));
        var rule = PackageBoundaryRules.Load()[project.PackageId];

        Assert.Empty(ProjectFileAssertions.PackageReferences(project.ProjectPath));
        Assert.Equal(["../StateForge.Core/StateForge.Core.csproj"], ProjectFileAssertions.ProjectReferences(project.ProjectPath));
        PackageBoundaryRules.AssertNoForbiddenDependencies(ProjectFileAssertions.PackageReferences(project.ProjectPath), rule);
    }

    [Fact]
    public void AspNetCorePackageHasNoForbiddenFilesWhenArtifactExists()
    {
        var project = PackableProject.All.Single(p => string.Equals(p.Name, "AspNetCore", StringComparison.Ordinal));
        var package = ReleaseArtifactLocator.FindPackage(project);
        if (package is null) return;
        PackageBoundaryRules.AssertNoForbiddenFiles(PackageArchiveInspector.Inspect(package).Files, PackageBoundaryRules.Load()[project.PackageId]);
    }
}
