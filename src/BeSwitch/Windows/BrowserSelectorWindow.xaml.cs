using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using BeSwitch.ViewModels;

namespace BeSwitch.Windows;

/// <summary>
/// Browser selector popup window.
/// </summary>
public partial class BrowserSelectorWindow : Window
{
    private readonly BrowserSelectorViewModel _viewModel;

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetCursorPos(out POINT lpPoint);

    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    public BrowserSelectorWindow(string url)
    {
        InitializeComponent();
        
        _viewModel = new BrowserSelectorViewModel();
        DataContext = _viewModel;
        
        _viewModel.Initialize(url);
        _viewModel.BrowserSelected += () => Close();

        // Position near cursor
        PositionNearCursor();
    }

    private void PositionNearCursor()
    {
        if (GetCursorPos(out POINT cursorPos))
        {
            // Get screen dimensions
            var screenWidth = SystemParameters.PrimaryScreenWidth;
            var screenHeight = SystemParameters.PrimaryScreenHeight;
            
            // Ensure window stays on screen
            double left = cursorPos.X;
            double top = cursorPos.Y;

            if (left + Width > screenWidth)
                left = screenWidth - Width - 10;
            if (top + 400 > screenHeight) // Estimate height
                top = screenHeight - 400 - 10;
            if (left < 0) left = 10;
            if (top < 0) top = 10;

            Left = left;
            Top = top;
        }
    }

    private void Window_KeyDown(object sender, KeyEventArgs e)
    {
        // Handle number keys 1-9 for quick selection
        if (e.Key >= Key.D1 && e.Key <= Key.D9)
        {
            int number = e.Key - Key.D0;
            _viewModel.SelectByNumber(number);
            e.Handled = true;
        }
        else if (e.Key >= Key.NumPad1 && e.Key <= Key.NumPad9)
        {
            int number = e.Key - Key.NumPad0;
            _viewModel.SelectByNumber(number);
            e.Handled = true;
        }
        else if (e.Key == Key.Escape)
        {
            Close();
            e.Handled = true;
        }
    }

    protected override void OnDeactivated(EventArgs e)
    {
        base.OnDeactivated(e);
        // Close when focus is lost
        Close();
    }
}
