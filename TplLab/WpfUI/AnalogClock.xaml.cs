using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace WpfUI;

public partial class AnalogClock : UserControl
{
    private readonly DispatcherTimer _timer;
    private TaskCompletionSource<DateTime>? _tcs;

    private static readonly Color _faceStrokeColor = Color.FromRgb(0xB6, 0xD4, 0xE8);
    private static readonly Color _faceFillColor = Colors.Transparent;
    private static readonly Color _tickColor = Color.FromRgb(0xAF, 0xCF, 0xE5);
    private static readonly Color _numberColor = Color.FromRgb(0x9E, 0xC3, 0xDD);
    private static readonly Color _hourHandColor = Color.FromRgb(0x96, 0xBD, 0xDA);
    private static readonly Color _minuteHandColor = Color.FromRgb(0xA6, 0xC8, 0xE1);
    private static readonly Color _secondHandColor = Color.FromRgb(0xBF, 0xD9, 0xEA);
    private static readonly Color _centerDotColor = Color.FromRgb(0x9E, 0xC3, 0xDD);

    private readonly SolidColorBrush _faceStrokeBrush = new(_faceStrokeColor);
    private readonly SolidColorBrush _faceFillBrush = new(_faceFillColor);
    private readonly SolidColorBrush _tickBrush = new(_tickColor);
    private readonly SolidColorBrush _numberBrush = new(_numberColor);
    private readonly SolidColorBrush _hourHandBrush = new(_hourHandColor);
    private readonly SolidColorBrush _minuteHandBrush = new(_minuteHandColor);
    private readonly SolidColorBrush _secondHandBrush = new(_secondHandColor);
    private readonly SolidColorBrush _centerDotBrush = new(_centerDotColor);

    public Task Get10SecondsTask()
    {
        if (_tcs != null && _tcs.Task.Status == TaskStatus.Running)
            return _tcs.Task;

        _tcs = new();
        return _tcs.Task;
    }

    public AnalogClock()
    {
        InitializeComponent();
        ApplyColors();
        DrawTickMarks();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(10)
        };
        _timer.Tick += (s, e) => UpdateClockHands();

        Loaded += (s, e) =>
        {
            UpdateClockHands();
            _timer.Start();
        };

        Unloaded += (s, e) => _timer.Stop();
    }

    private void ApplyColors()
    {
        clockFace.Stroke = _faceStrokeBrush;
        clockFace.Fill = _faceFillBrush;
        hourHand.Stroke = _hourHandBrush;
        minuteHand.Stroke = _minuteHandBrush;
        secondHand.Stroke = _secondHandBrush;
        centerDot.Fill = _centerDotBrush;
    }

    private void DrawTickMarks()
    {
        const double centerX = 100;
        const double centerY = 100;
        const double radius = 96;

        for (int i = 0; i < 60; i++)
        {
            double angle = i * 6.0 * Math.PI / 180.0;
            bool isHour = i % 5 == 0;

            double outerX = centerX + radius * Math.Sin(angle);
            double outerY = centerY - radius * Math.Cos(angle);

            double innerRadius = isHour ? radius - 12 : radius - 5;
            double innerX = centerX + innerRadius * Math.Sin(angle);
            double innerY = centerY - innerRadius * Math.Cos(angle);

            var tick = new Line
            {
                X1 = innerX,
                Y1 = innerY,
                X2 = outerX,
                Y2 = outerY,
                Stroke = _tickBrush,
                StrokeThickness = isHour ? 2 : 0.8,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };
            clockCanvas.Children.Add(tick);

            if (isHour)
            {
                int hour = i / 5;
                if (hour == 0) hour = 12;

                double textRadius = radius - 22;
                double textX = centerX + textRadius * Math.Sin(angle);
                double textY = centerY - textRadius * Math.Cos(angle);

                var text = new TextBlock
                {
                    Text = hour.ToString(),
                    FontSize = 12,
                    FontWeight = FontWeights.Light,
                    Foreground = _numberBrush,
                    TextAlignment = TextAlignment.Center
                };

                text.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                double textWidth = text.DesiredSize.Width;
                double textHeight = text.DesiredSize.Height;

                Canvas.SetLeft(text, textX - textWidth / 2);
                Canvas.SetTop(text, textY - textHeight / 2);
                clockCanvas.Children.Add(text);
            }
        }
    }

    private void UpdateClockHands()
    {
        var now = DateTime.Now;
        double secondWithFraction = now.Second + now.Millisecond / 1000.0;

        double secondAngle = secondWithFraction * 6.0;
        double minuteAngle = (now.Minute + secondWithFraction / 60.0) * 6.0;
        double hourAngle = ((now.Hour % 12) + now.Minute / 60.0 + secondWithFraction / 3600.0) * 30.0;

        secondRotation.Angle = secondAngle;
        minuteRotation.Angle = minuteAngle;
        hourRotation.Angle = hourAngle;

        if(now.Second % 10 == 0)
        {
            _tcs?.TrySetResult(now);
        }
    }
}
