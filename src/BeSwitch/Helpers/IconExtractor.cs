using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace BeSwitch.Helpers;

/// <summary>
/// Extracts icons from executable files.
/// </summary>
public static class IconExtractor
{
    [DllImport("shell32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr ExtractIcon(IntPtr hInst, string lpszExeFileName, int nIconIndex);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr hIcon);

    /// <summary>
    /// Extracts the icon from an executable file and returns it as an ImageSource.
    /// </summary>
    public static ImageSource? ExtractIconFromFile(string filePath)
    {
        if (string.IsNullOrEmpty(filePath) || !System.IO.File.Exists(filePath))
            return null;

        IntPtr hIcon = IntPtr.Zero;
        try
        {
            hIcon = ExtractIcon(IntPtr.Zero, filePath, 0);
            if (hIcon == IntPtr.Zero || hIcon.ToInt32() == 1)
                return null;

            var iconSource = Imaging.CreateBitmapSourceFromHIcon(
                hIcon,
                Int32Rect.Empty,
                BitmapSizeOptions.FromEmptyOptions());

            iconSource.Freeze();
            return iconSource;
        }
        catch
        {
            return null;
        }
        finally
        {
            if (hIcon != IntPtr.Zero && hIcon.ToInt32() != 1)
                DestroyIcon(hIcon);
        }
    }

    /// <summary>
    /// Gets a default browser icon when extraction fails.
    /// </summary>
    public static ImageSource GetDefaultBrowserIcon()
    {
        var visual = new DrawingVisual();
        using (var context = visual.RenderOpen())
        {
            context.DrawRoundedRectangle(
                new SolidColorBrush(Color.FromRgb(0, 120, 215)),
                null,
                new Rect(0, 0, 32, 32),
                4, 4);
        }

        var bitmap = new RenderTargetBitmap(32, 32, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(visual);
        bitmap.Freeze();
        return bitmap;
    }
}
