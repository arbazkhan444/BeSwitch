using System;
using System.Linq;
using System.Windows;
using BeSwitch.Services;
using BeSwitch.Windows;

namespace BeSwitch;

/// <summary>
/// Application entry point that handles URL arguments and registration.
/// </summary>
public partial class App : Application
{
    private void Application_Startup(object sender, StartupEventArgs e)
    {
        var args = e.Args;

        // Handle registration commands (require admin)
        if (args.Contains("--register", StringComparer.OrdinalIgnoreCase))
        {
            var regService = new RegistrationService();
            regService.Register();
            Shutdown();
            return;
        }

        if (args.Contains("--unregister", StringComparer.OrdinalIgnoreCase))
        {
            var regService = new RegistrationService();
            regService.Unregister();
            Shutdown();
            return;
        }

        // Handle URL argument - show browser selector
        string? url = args.FirstOrDefault(a => 
            a.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            a.StartsWith("https://", StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrEmpty(url))
        {
            // Show browser selector popup
            var selectorWindow = new BrowserSelectorWindow(url);
            selectorWindow.ShowDialog();
            Shutdown();
            return;
        }

        // No URL provided - show settings/registration window
        ShowSettingsWindow();
    }

    private void ShowSettingsWindow()
    {
        var regService = new RegistrationService();
        
        if (!regService.IsRegistered())
        {
            var result = MessageBox.Show(
                "BeSwitch needs to register as a browser in Windows.\n\n" +
                "After registration, go to Settings → Default Apps → Web Browser and select BeSwitch.\n\n" +
                "Register now? (Requires administrator privileges)",
                "BeSwitch Setup",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (regService.Register())
                {
                    MessageBox.Show(
                        "Registration successful!\n\n" +
                        "Now opening Windows Settings.\n" +
                        "Please select 'BeSwitch' as your default web browser.",
                        "BeSwitch",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                    
                    regService.OpenDefaultAppsSettings();
                }
                else
                {
                    MessageBox.Show(
                        "Registration failed. Please run BeSwitch as administrator.",
                        "BeSwitch",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
        }
        else
        {
            var result = MessageBox.Show(
                "BeSwitch is registered as a browser.\n\n" +
                "• Open Settings - Configure default browser\n" +
                "• Unregister - Remove BeSwitch from browser list\n\n" +
                "Open Windows Settings?",
                "BeSwitch",
                MessageBoxButton.YesNo,
                MessageBoxImage.Information);

            if (result == MessageBoxResult.Yes)
            {
                regService.OpenDefaultAppsSettings();
            }
        }

        Shutdown();
    }
}
