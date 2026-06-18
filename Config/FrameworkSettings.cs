namespace PlaywrightCSharpFramework.Config;

public sealed class FrameworkSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public string Browser { get; set; } = "chromium";
    public bool Headless { get; set; } = true;
    public int SlowMoMilliseconds { get; set; }
    public int ActionTimeoutMilliseconds { get; set; } = 10_000;
    public int NavigationTimeoutMilliseconds { get; set; } = 30_000;
    public string Username { get; set; } = "standard_user";
    public string Password { get; set; } = "secret_sauce";
    public string ReportType { get; set; } = "both";
    public bool CaptureScreenshotOnFailure { get; set; } = true;
    public bool CaptureTraceOnFailure { get; set; } = true;
    public bool RecordVideo { get; set; } = true;
}