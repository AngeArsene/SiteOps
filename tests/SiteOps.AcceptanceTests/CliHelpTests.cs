using System.Diagnostics;

namespace SiteOps.AcceptanceTests;

public class CliHelpTests
{
    [Fact]
    public async Task HelpShouldDisplayApplicationNameAndExitSuccessfully()
    {
        // Arrange
        string application = Path.Combine(AppContext.BaseDirectory, "SiteOps.Cli.dll");
        Assert.True(File.Exists(application), $"Application introuvable : {application}");

        ProcessStartInfo startInfo = new("dotnet")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false
        };

        startInfo.ArgumentList.Add(application);
        startInfo.ArgumentList.Add("--help");

        // Act
        using Process process = Process.Start(startInfo)!;
        var output = process.StandardOutput.ReadToEndAsync();
        var error = process.StandardError.ReadToEndAsync();

        try {
            await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10));
        } catch (TimeoutException) {
            process.Kill(entireProcessTree: true);
            await process.WaitForExitAsync();
            throw;
        }

        await error;

        // Assert
        Assert.Contains("SiteOps", await output);
        Assert.Equal(0, process.ExitCode);
    }
}
