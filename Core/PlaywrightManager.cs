using Microsoft.Playwright;
using PlaywrightCSharpFramework.Config;
using PlaywrightCSharpFramework.Utilities;

namespace PlaywrightCSharpFramework.Core;

public sealed class PlaywrightManager : IAsyncDisposable
{
    private readonly FrameworkSettings _settings;

    private IPlaywright? _playwright;
    private IBrowser? _browser;

    public IBrowserContext Context { get; private set; } = null!;
    public IPage Page { get; private set; } = null!;

    public PlaywrightManager(FrameworkSettings settings)
    {
        _settings = settings;
    }

    public async Task StartAsync()
    {
        _playwright = await Microsoft.Playwright.Playwright.CreateAsync();

        _browser = _settings.Browser.ToLowerInvariant() switch
        {
            "firefox" => await _playwright.Firefox.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = _settings.Headless,
                    SlowMo = _settings.SlowMoMilliseconds
                }),

            "webkit" => await _playwright.Webkit.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = _settings.Headless,
                    SlowMo = _settings.SlowMoMilliseconds
                }),

            _ => await _playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = _settings.Headless,
                    SlowMo = _settings.SlowMoMilliseconds
                })
        };

        Context = await _browser.NewContextAsync(
            new BrowserNewContextOptions
            {
                RecordVideoDir = _settings.RecordVideo
                    ? ArtifactPaths.Videos
                    : null
            });

        await Context.Tracing.StartAsync(new TracingStartOptions
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });

        Page = await Context.NewPageAsync();

        Page.SetDefaultTimeout(_settings.ActionTimeoutMilliseconds);
        Page.SetDefaultNavigationTimeout(
            _settings.NavigationTimeoutMilliseconds);
    }

    public async ValueTask DisposeAsync()
    {
        if (Context is not null)
        {
            await Context.CloseAsync();
        }

        if (_browser is not null)
        {
            await _browser.CloseAsync();
        }

        _playwright?.Dispose();
    }
}