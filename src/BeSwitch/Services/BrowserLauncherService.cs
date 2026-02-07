using System;
using System.Diagnostics;
using BeSwitch.Models;

namespace BeSwitch.Services;

/// <summary>
/// Service for launching browsers with URLs.
/// </summary>
public class BrowserLauncherService
{
    /// <summary>
    /// Launches the specified browser with the given URL.
    /// </summary>
    public bool LaunchBrowser(Browser browser, string url)
    {
        if (string.IsNullOrEmpty(browser.ExecutablePath))
            return false;

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = browser.ExecutablePath,
                Arguments = $"\"{url}\"",
                UseShellExecute = true
            };

            Process.Start(psi);
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to launch browser: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Launches the browser in incognito/private mode if supported.
    /// </summary>
    public bool LaunchBrowserIncognito(Browser browser, string url)
    {
        if (string.IsNullOrEmpty(browser.ExecutablePath))
            return false;

        try
        {
            var incognitoArg = GetIncognitoArgument(browser);
            var psi = new ProcessStartInfo
            {
                FileName = browser.ExecutablePath,
                Arguments = $"{incognitoArg} \"{url}\"",
                UseShellExecute = true
            };

            Process.Start(psi);
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Failed to launch browser in incognito: {ex.Message}");
            return false;
        }
    }

    private static string GetIncognitoArgument(Browser browser)
    {
        var name = browser.Name.ToLowerInvariant();
        
        if (name.Contains("chrome") || name.Contains("chromium") || name.Contains("brave"))
            return "--incognito";
        if (name.Contains("firefox"))
            return "-private-window";
        if (name.Contains("edge"))
            return "--inprivate";
        if (name.Contains("opera"))
            return "--private";
        
        return "--incognito"; // Default to Chrome-style
    }
}
