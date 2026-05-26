using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using DrawingRectangle = System.Drawing.Rectangle;
using WpfPoint = System.Windows.Point;
using WpfRect = System.Windows.Rect;

namespace ClipShot.Windows;

public partial class RegionSelectWindow : Window
{
    private readonly Action<DrawingRectangle> _onComplete;
    private WpfPoint _start;
    private bool _dragging;

    public RegionSelectWindow(Action<DrawingRectangle> onComplete)
    {
        InitializeComponent();
        _onComplete = onComplete;
        Left = SystemParameters.VirtualScreenLeft;
        Top = SystemParameters.VirtualScreenTop;
        Width = SystemParameters.VirtualScreenWidth;
        Height = SystemParameters.VirtualScreenHeight;
    }

    private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        _dragging = true;
        _start = e.GetPosition(OverlayCanvas);
        SelectionRect.Visibility = Visibility.Visible;
        CaptureMouse();
        UpdateSelection(e.GetPosition(OverlayCanvas));
    }

    private void Window_MouseMove(object sender, System.Windows.Input.MouseEventArgs e)
    {
        if (!_dragging)
            return;
        UpdateSelection(e.GetPosition(OverlayCanvas));
    }

    private void Window_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_dragging)
            return;
        _dragging = false;
        ReleaseMouseCapture();

        var end = e.GetPosition(OverlayCanvas);
        var rect = CreateRect(_start, end);
        if (rect.Width < 4 || rect.Height < 4)
        {
            Close();
            return;
        }

        var screenRect = new DrawingRectangle(
            (int)(Left + rect.X),
            (int)(Top + rect.Y),
            (int)rect.Width,
            (int)rect.Height);

        Close();
        _onComplete(screenRect);
    }

    private void Window_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
            Close();
    }

    private void UpdateSelection(WpfPoint current)
    {
        var rect = CreateRect(_start, current);
        Canvas.SetLeft(SelectionRect, rect.X);
        Canvas.SetTop(SelectionRect, rect.Y);
        SelectionRect.Width = rect.Width;
        SelectionRect.Height = rect.Height;
    }

    private static WpfRect CreateRect(WpfPoint a, WpfPoint b)
    {
        var x = Math.Min(a.X, b.X);
        var y = Math.Min(a.Y, b.Y);
        var w = Math.Abs(a.X - b.X);
        var h = Math.Abs(a.Y - b.Y);
        return new WpfRect(x, y, w, h);
    }
}
