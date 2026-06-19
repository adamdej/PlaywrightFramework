using Serilog;

namespace PlaywrightCSharpFramework.Utilities;

public static class Logging
{
    public static void Configure()
    {
        Directory.CreateDirectory(ArtifactPaths.Logs);

        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .WriteTo.File(
                Path.Combine(ArtifactPaths.Logs, "playwright.log"),
                rollingInterval: RollingInterval.Day, shared: true)
            .CreateLogger();
    }
}