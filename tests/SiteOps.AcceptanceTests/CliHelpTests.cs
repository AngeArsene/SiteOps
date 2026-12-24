using System.Diagnostics;

namespace SiteOps.AcceptanceTests;

public class CliHelpTests
{
    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    public async Task HelpShouldDisplayApplicationNameAndExitSuccessfully(string argument)
    {
        // Arrange
        string application = Path.Combine(AppContext.BaseDirectory, "SiteOps.Cli.dll");
        Assert.True(File.Exists(application), $"Application introuvable : {application}");

        ProcessStartInfo startInfo = new("dotnet")
        {
            RedirectStandardOutput = true,
            UseShellExecute = false
        };

        startInfo.ArgumentList.Add(application);
        startInfo.ArgumentList.Add(argument);

        // Act
        using Process process = Process.Start(startInfo)!;
        var output = process.StandardOutput.ReadToEndAsync();

        try {
            await process.WaitForExitAsync().WaitAsync(TimeSpan.FromSeconds(10));
        } catch (TimeoutException) {
            process.Kill(entireProcessTree: true);
            await process.WaitForExitAsync();
            throw;
        }

        // Assert
        Assert.Contains("SiteOps", await output);
        Assert.Equal(0, process.ExitCode);
    }
}
