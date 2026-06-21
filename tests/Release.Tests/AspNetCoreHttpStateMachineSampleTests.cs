using Release.Tests.TestSupport;

namespace Release.Tests;

public sealed class AspNetCoreHttpStateMachineSampleTests
{
    [Fact]
    public void AspNetCoreHttpStateMachineSampleBuilds()
    {
        CommandRunner.Run("dotnet", "build samples/AspNetCore.HttpStateMachineSample/AspNetCore.HttpStateMachineSample.csproj --configuration Release --no-restore");
    }
}
