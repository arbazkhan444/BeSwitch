using System.Windows.Media;

namespace BeSwitch.Models;

/// <summary>
/// Represents an installed web browser on the system.
/// </summary>
public class Browser
{
    /// <summary>
    /// Display name of the browser (e.g., "Google Chrome").
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The ProgId used for URL protocol associations (e.g., "ChromeHTML").
    /// </summary>
    public string ProgId { get; set; } = string.Empty;

    /// <summary>
    /// Full path to the browser executable.
    /// </summary>
    public string ExecutablePath { get; set; } = string.Empty;

    /// <summary>
    /// The browser's icon extracted from the executable.
    /// </summary>
    public ImageSource? Icon { get; set; }

    /// <summary>
    /// Keyboard shortcut number (1-9) for quick selection.
    /// </summary>
    public int ShortcutNumber { get; set; }

    /// <summary>
    /// Command line arguments template for opening URLs.
    /// Use %URL% as placeholder.
    /// </summary>
    public string CommandLineArgs { get; set; } = "\"%1\"";

    public override string ToString() => Name;
}
