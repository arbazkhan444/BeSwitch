using System.Collections.ObjectModel;
using BeSwitch.Models;
using BeSwitch.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace BeSwitch.ViewModels;

/// <summary>
/// ViewModel for the browser selector popup.
/// </summary>
public partial class BrowserSelectorViewModel : ObservableObject
{
    private readonly BrowserDetectionService _browserDetectionService;
    private readonly BrowserLauncherService _browserLauncherService;

    [ObservableProperty]
    private ObservableCollection<Browser> _browsers = new();

    [ObservableProperty]
    private string _url = string.Empty;

    [ObservableProperty]
    private string _displayUrl = string.Empty;

    [ObservableProperty]
    private bool _rememberForDomain;

    [ObservableProperty]
    private string _domain = string.Empty;

    public event System.Action? BrowserSelected;

    public BrowserSelectorViewModel()
    {
        _browserDetectionService = new BrowserDetectionService();
        _browserLauncherService = new BrowserLauncherService();
    }

    public void Initialize(string url)
    {
        Url = url;
        DisplayUrl = TruncateUrl(url, 50);
        Domain = ExtractDomain(url);

        var detectedBrowsers = _browserDetectionService.GetInstalledBrowsers();
        Browsers.Clear();
        foreach (var browser in detectedBrowsers)
        {
            Browsers.Add(browser);
        }
    }

    [RelayCommand]
    private void SelectBrowser(Browser? browser)
    {
        if (browser == null) return;

        _browserLauncherService.LaunchBrowser(browser, Url);
        BrowserSelected?.Invoke();
    }

    [RelayCommand]
    private void SelectBrowserIncognito(Browser? browser)
    {
        if (browser == null) return;

        _browserLauncherService.LaunchBrowserIncognito(browser, Url);
        BrowserSelected?.Invoke();
    }

    public void SelectByNumber(int number)
    {
        var browser = Browsers.FirstOrDefault(b => b.ShortcutNumber == number);
        if (browser != null)
        {
            SelectBrowser(browser);
        }
    }

    private static string TruncateUrl(string url, int maxLength)
    {
        if (url.Length <= maxLength) return url;
        return url.Substring(0, maxLength - 3) + "...";
    }

    private static string ExtractDomain(string url)
    {
        try
        {
            var uri = new System.Uri(url);
            return uri.Host;
        }
        catch
        {
            return string.Empty;
        }
    }
}
