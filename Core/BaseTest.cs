using Allure.Net.Commons;
using AventStack.ExtentReports;
using Microsoft.Playwright;
using NUnit.Framework.Interfaces;
using PlaywrightCSharpFramework.Config;
using PlaywrightCSharpFramework.Reporting;
using PlaywrightCSharpFramework.Utilities;
using Serilog;

namespace PlaywrightCSharpFramework.Core;

public abstract class BaseTest
{
    protected FrameworkSettings Settings = null!;
    protected PlaywrightManager Manager = null!;
    protected IPage Page => Manager.Page;
    private ExtentTest _extentTest = null!;

    [SetUp]
    public async Task SetUp()
    {
        Logging.Configure();
        Settings = SettingsLoader.Load();
        Manager = new PlaywrightManager(Settings);
        await Manager.StartAsync();

        _extentTest = ExtentReportManager.StartTest(TestContext.CurrentContext.Test.Name);
        Log.Information("Started test {TestName}", TestContext.CurrentContext.Test.Name);
    }

    [TearDown]
    public async Task TearDown()
    {
        bool failed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
        string safeName = string.Concat(TestContext.CurrentContext.Test.Name
            .Select(ch => Path.GetInvalidFileNameChars().Contains(ch) ? '_' : ch));
        string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");

        try
        {
            if (failed && Settings.CaptureScreenshotOnFailure)
            {
                string screenshot = Path.Combine(ArtifactPaths.Screenshots,
                    $"{safeName}-{stamp}.png");
                await Page.ScreenshotAsync(new() { Path = screenshot, FullPage = true });
                _extentTest.AddScreenCaptureFromPath(screenshot);
                AllureApi.AddAttachment("Failure screenshot", "image/png", screenshot);
                Log.Error("Test failed: {TestName}", TestContext.CurrentContext.Test.Name);
                Log.Information("Screenshot saved to {Path}", screenshot);
            }
            else
            {
                Log.Information("Test passed: {TestName}", TestContext.CurrentContext.Test.Name);
            }

            if (failed)
                _extentTest.Fail(TestContext.CurrentContext.Result.Message ?? "Failed");
            else
                _extentTest.Pass("Test passed");
        }
        finally
        {
            await Manager.DisposeAsync();

            // Attach video to Allure after context closes
            if (failed && Settings.RecordVideo)
            {
                var videoPath = await Page.Video!.PathAsync();
                if (File.Exists(videoPath))
                {
                    AllureApi.AddAttachment("Failure video", "video/webm", videoPath);
                }
            }

            ExtentReportManager.Flush();
        }
    }
}