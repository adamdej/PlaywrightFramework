using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;
using PlaywrightCSharpFramework.Utilities;

namespace PlaywrightCSharpFramework.Reporting;

public static class ExtentReportManager
{
    private static readonly Lazy<ExtentReports> InstanceHolder = new(CreateReport);

    public static ExtentTest StartTest(string name)
        => InstanceHolder.Value.CreateTest(name);

    public static void Flush() => InstanceHolder.Value.Flush();

    private static ExtentReports CreateReport()
    {
        var reportPath = Path.Combine(ArtifactPaths.Extent, "PlaywrightReport.html");
        var reporter = new ExtentSparkReporter(reportPath);
        var extent = new ExtentReports();
        extent.AttachReporter(reporter);
        extent.AddSystemInfo("Framework", "Playwright .NET + NUnit");
        return extent;
    }
}