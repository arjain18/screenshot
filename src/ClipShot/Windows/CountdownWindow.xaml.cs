using System.Windows;
using System.Windows.Threading;

namespace ClipShot.Windows;

public partial class CountdownWindow : Window
{
    private readonly DispatcherTimer _timer;
    private int _remaining;

    public CountdownWindow(int seconds, Action onFinished)
    {
        InitializeComponent();
        _remaining = seconds;
        CountdownText.Text = _remaining.ToString();

        _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        _timer.Tick += (_, _) =>
        {
            _remaining--;
            if (_remaining <= 0)
            {
                _timer.Stop();
                Close();
                onFinished();
            }
            else
            {
                CountdownText.Text = _remaining.ToString();
            }
        };
        Loaded += (_, _) => _timer.Start();
    }
}
