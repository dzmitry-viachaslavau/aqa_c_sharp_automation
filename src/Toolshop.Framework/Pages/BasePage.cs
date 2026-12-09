using Microsoft.Playwright;
using Toolshop.Framework.Pages.Components;

namespace Toolshop.Framework.Pages;

/// <summary>Common part of every page: the Playwright page and the header.</summary>
public abstract class BasePage(IPage page)
{
    protected IPage Page { get; } = page;

    public Header Header => new(Page);
}