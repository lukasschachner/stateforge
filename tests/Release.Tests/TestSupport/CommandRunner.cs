using System.Diagnostics;

namespace Release.Tests.TestSupport;

internal static class CommandRunner
{
    public static string Run(string fileName, string arguments, int timeoutSeconds = 60)
    {
        using var process = new Process();
        process.StartInfo = new ProcessStartInfo(fileName, arguments)
        {
            WorkingDirectory = ProjectPaths.RepositoryRoot,
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false
        };
        process.Start();
        var output = process.StandardOutput.ReadToEnd();
        var error = process.StandardError.ReadToEnd();
        if (!process.WaitForExit(timeoutSeconds * 1000))
        {
            try
            {
                process.Kill(true);
            }
            catch
            {
            }

            Assert.Fail($"Command timed out: {fileName} {arguments}");
        }

        var combinedOutput = output + error;
        Assert.True(process.ExitCode == 0, $"Command failed ({process.ExitCode}): {fileName} {arguments}\n{combinedOutput}");
        return combinedOutput;
    }
}