using Microsoft.UI.Xaml;

namespace FluentCleaner.Services;

// swaps the whole window for a page of its own (plugins, later designs) and back, like Classic's NavigationManager.
// the tabs arent rebuilt, they just wait aside. the page brings its own drag strip
public class NavigationManager(Window window, UIElement titleBar)
{
    private UIElement? _home;
    private TaskCompletionSource? _back;

    // done when Back is called
    public Task Show(FrameworkElement page, UIElement dragArea)
    {
        _home ??= window.Content;
        page.RequestedTheme = ((FrameworkElement)_home).RequestedTheme;
        window.Content = page;
        window.SetTitleBar(dragArea);
        return (_back = new()).Task;
    }

    public void Back()
    {
        if (_home is null) return;
        (window.Content, _home) = (_home, null);
        window.SetTitleBar(titleBar);
        _back?.TrySetResult();
    }
}
