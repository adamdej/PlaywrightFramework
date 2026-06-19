using Microsoft.Playwright;

namespace PlaywrightCSharpFramework.Pages;

public sealed class InventoryPage
{
    private readonly IPage _page;

    public InventoryPage(IPage page)
    {
        _page = page;
    }

    public async Task<bool> IsLoadedAsync()
    {
        return await _page.GetByText("Products")
            .IsVisibleAsync();
    }

    public async Task<int> ProductCountAsync()
    {
        return await _page
            .Locator(".inventory_item")
            .CountAsync();
    }
}