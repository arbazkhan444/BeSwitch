using System;
using System.Diagnostics;
using System.IO;
using System.Security.Principal;
using Microsoft.Win32;

namespace BeSwitch.Services;

/// <summary>
/// Service for registering BeSwitch as a browser in Windows.
/// </summary>
public class RegistrationService
{
    private const string AppName = "BeSwitch";
    private const string AppDescription = "BeSwitch - Choose your browser for each link";
    private const string ProgId = "BeSwitch.Url";

    /// <summary>
    /// Checks if the application is running with administrator privileges.
    /// </summary>
    public static bool IsRunningAsAdmin()
    {
        using var identity = WindowsIdentity.GetCurrent();
        var principal = new WindowsPrincipal(identity);
        return principal.IsInRole(WindowsBuiltInRole.Administrator);
    }

    /// <summary>
    /// Gets the path to the current executable.
    /// </summary>
    public static string GetExecutablePath()
    {
        return Process.GetCurrentProcess().MainModule?.FileName 
            ?? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "BeSwitch.exe");
    }

    /// <summary>
    /// Checks if BeSwitch is registered as a browser.
    /// </summary>
    public bool IsRegistered()
    {
        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(
                $@"SOFTWARE\Clients\StartMenuInternet\{AppName}");
            return key != null;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Registers BeSwitch as a browser in Windows.
    /// Requires administrator privileges.
    /// </summary>
    public bool Register()
    {
        if (!IsRunningAsAdmin())
        {
            return RestartAsAdmin("--register");
        }

        try
        {
            var exePath = GetExecutablePath();
            var iconPath = $"{exePath},0";

            // Register in StartMenuInternet
            using (var key = Registry.LocalMachine.CreateSubKey(
                $@"SOFTWARE\Clients\StartMenuInternet\{AppName}"))
            {
                key.SetValue(null, AppDescription);
            }

            // Capabilities
            using (var key = Registry.LocalMachine.CreateSubKey(
                $@"SOFTWARE\Clients\StartMenuInternet\{AppName}\Capabilities"))
            {
                key.SetValue("ApplicationName", AppName);
                key.SetValue("ApplicationDescription", AppDescription);
                key.SetValue("ApplicationIcon", iconPath);
            }

            // URL Associations
            using (var key = Registry.LocalMachine.CreateSubKey(
                $@"SOFTWARE\Clients\StartMenuInternet\{AppName}\Capabilities\URLAssociations"))
            {
                key.SetValue("http", ProgId);
                key.SetValue("https", ProgId);
            }

            // Default Icon
            using (var key = Registry.LocalMachine.CreateSubKey(
                $@"SOFTWARE\Clients\StartMenuInternet\{AppName}\DefaultIcon"))
            {
                key.SetValue(null, iconPath);
            }

            // Shell open command
            using (var key = Registry.LocalMachine.CreateSubKey(
                $@"SOFTWARE\Clients\StartMenuInternet\{AppName}\shell\open\command"))
            {
                key.SetValue(null, $"\"{exePath}\" \"%1\"");
            }

            // Register ProgId in HKCR
            using (var key = Registry.ClassesRoot.CreateSubKey(ProgId))
            {
                key.SetValue(null, "BeSwitch URL");
                key.SetValue("URL Protocol", "");
            }

            using (var key = Registry.ClassesRoot.CreateSubKey($@"{ProgId}\DefaultIcon"))
            {
                key.SetValue(null, iconPath);
            }

            using (var key = Registry.ClassesRoot.CreateSubKey($@"{ProgId}\shell\open\command"))
            {
                key.SetValue(null, $"\"{exePath}\" \"%1\"");
            }

            // Register in RegisteredApplications
            using (var key = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\RegisteredApplications", true))
            {
                key?.SetValue(AppName, $@"SOFTWARE\Clients\StartMenuInternet\{AppName}\Capabilities");
            }

            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Registration failed: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Unregisters BeSwitch from Windows.
    /// Requires administrator privileges.
    /// </summary>
    public bool Unregister()
    {
        if (!IsRunningAsAdmin())
        {
            return RestartAsAdmin("--unregister");
        }

        try
        {
            // Remove from StartMenuInternet
            Registry.LocalMachine.DeleteSubKeyTree(
                $@"SOFTWARE\Clients\StartMenuInternet\{AppName}", false);

            // Remove ProgId
            Registry.ClassesRoot.DeleteSubKeyTree(ProgId, false);

            // Remove from RegisteredApplications
            using (var key = Registry.LocalMachine.OpenSubKey(
                @"SOFTWARE\RegisteredApplications", true))
            {
                key?.DeleteValue(AppName, false);
            }

            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Unregistration failed: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Opens Windows Settings to the Default Apps page.
    /// </summary>
    public void OpenDefaultAppsSettings()
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "ms-settings:defaultapps",
                UseShellExecute = true
            });
        }
        catch { }
    }

    private bool RestartAsAdmin(string arguments)
    {
        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = GetExecutablePath(),
                Arguments = arguments,
                Verb = "runas",
                UseShellExecute = true
            };
            Process.Start(psi);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
