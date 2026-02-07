using System;
using System.Collections.Generic;
using BeSwitch.Helpers;
using BeSwitch.Models;
using Microsoft.Win32;

namespace BeSwitch.Services;

/// <summary>
/// Service for detecting installed browsers on the system.
/// </summary>
public class BrowserDetectionService
{
    private const string StartMenuInternetKey = @"SOFTWARE\Clients\StartMenuInternet";
    private const string StartMenuInternetKey32 = @"SOFTWARE\WOW6432Node\Clients\StartMenuInternet";

    private List<Browser>? _cachedBrowsers;

    /// <summary>
    /// Gets all installed browsers on the system.
    /// </summary>
    public List<Browser> GetInstalledBrowsers()
    {
        if (_cachedBrowsers != null)
            return _cachedBrowsers;

        return RefreshBrowsers();
    }

    /// <summary>
    /// Refreshes the list of installed browsers.
    /// </summary>
    public List<Browser> RefreshBrowsers()
    {
        var browsers = new List<Browser>();
        var addedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        // Check HKLM 64-bit
        AddBrowsersFromRegistry(Registry.LocalMachine, StartMenuInternetKey, browsers, addedPaths);
        
        // Check HKLM 32-bit
        AddBrowsersFromRegistry(Registry.LocalMachine, StartMenuInternetKey32, browsers, addedPaths);
        
        // Check HKCU
        AddBrowsersFromRegistry(Registry.CurrentUser, StartMenuInternetKey, browsers, addedPaths);

        // Assign shortcut numbers
        for (int i = 0; i < browsers.Count && i < 9; i++)
        {
            browsers[i].ShortcutNumber = i + 1;
        }

        _cachedBrowsers = browsers;
        return browsers;
    }

    private void AddBrowsersFromRegistry(RegistryKey rootKey, string subKeyPath, 
        List<Browser> browsers, HashSet<string> addedPaths)
    {
        try
        {
            using var startMenuKey = rootKey.OpenSubKey(subKeyPath);
            if (startMenuKey == null) return;

            foreach (var browserKeyName in startMenuKey.GetSubKeyNames())
            {
                // Skip BeSwitch itself
                if (browserKeyName.Equals("BeSwitch", StringComparison.OrdinalIgnoreCase))
                    continue;

                try
                {
                    var browser = GetBrowserFromRegistryKey(startMenuKey, browserKeyName);
                    if (browser != null && !string.IsNullOrEmpty(browser.ExecutablePath) 
                        && !addedPaths.Contains(browser.ExecutablePath))
                    {
                        browsers.Add(browser);
                        addedPaths.Add(browser.ExecutablePath);
                    }
                }
                catch
                {
                    // Skip browsers that can't be read
                }
            }
        }
        catch
        {
            // Registry key doesn't exist or can't be accessed
        }
    }

    private Browser? GetBrowserFromRegistryKey(RegistryKey parentKey, string browserKeyName)
    {
        using var browserKey = parentKey.OpenSubKey(browserKeyName);
        if (browserKey == null) return null;

        var browser = new Browser
        {
            Name = browserKey.GetValue(null) as string ?? browserKeyName
        };

        // Get executable path from shell\open\command
        using (var commandKey = browserKey.OpenSubKey(@"shell\open\command"))
        {
            var command = commandKey?.GetValue(null) as string;
            if (!string.IsNullOrEmpty(command))
            {
                browser.ExecutablePath = ExtractExecutablePath(command);
            }
        }

        // Get ProgId from Capabilities
        using (var capabilitiesKey = browserKey.OpenSubKey("Capabilities"))
        {
            if (capabilitiesKey != null)
            {
                var appName = capabilitiesKey.GetValue("ApplicationName") as string;
                if (!string.IsNullOrEmpty(appName))
                    browser.Name = appName;

                using var urlAssocKey = capabilitiesKey.OpenSubKey("URLAssociations");
                if (urlAssocKey != null)
                {
                    browser.ProgId = urlAssocKey.GetValue("https") as string 
                        ?? urlAssocKey.GetValue("http") as string 
                        ?? string.Empty;
                }
            }
        }

        // Extract icon
        if (!string.IsNullOrEmpty(browser.ExecutablePath))
        {
            browser.Icon = IconExtractor.ExtractIconFromFile(browser.ExecutablePath);
        }

        browser.Icon ??= IconExtractor.GetDefaultBrowserIcon();

        return browser;
    }

    private static string ExtractExecutablePath(string command)
    {
        command = command.Trim();
        
        if (command.StartsWith("\""))
        {
            var endQuote = command.IndexOf("\"", 1);
            if (endQuote > 1)
                return command.Substring(1, endQuote - 1);
        }
        
        var spaceIndex = command.IndexOf(" ");
        return spaceIndex > 0 ? command.Substring(0, spaceIndex) : command;
    }
}
