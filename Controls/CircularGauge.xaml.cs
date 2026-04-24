using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SentinelMonitor.Controls;

public partial class CircularGauge
{
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(double), typeof(CircularGauge),
            new PropertyMetadata(0.0, OnValueChanged));

    public static readonly DependencyProperty MaximumProperty =
        DependencyProperty.Register(nameof(Maximum), typeof(double), typeof(CircularGauge),
            new PropertyMetadata(100.0, OnValueChanged));

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(CircularGauge),
            new PropertyMetadata(string.Empty, OnTitleChanged));

    public static readonly DependencyProperty SubtitleProperty =
        DependencyProperty.Register(nameof(Subtitle), typeof(string), typeof(CircularGauge),
            new PropertyMetadata(string.Empty, OnSubtitleChanged));

    public static readonly DependencyProperty WarningThresholdProperty =
        DependencyProperty.Register(nameof(WarningThreshold), typeof(double), typeof(CircularGauge),
            new PropertyMetadata(70.0));

    public static readonly DependencyProperty DangerThresholdProperty =
        DependencyProperty.Register(nameof(DangerThreshold), typeof(double), typeof(CircularGauge),
            new PropertyMetadata(90.0));

    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public double Maximum
    {
        get => (double)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public double WarningThreshold
    {
        get => (double)GetValue(WarningThresholdProperty);
        set => SetValue(WarningThresholdProperty, value);
    }

    public double DangerThreshold
    {
        get => (double)GetValue(DangerThresholdProperty);
        set => SetValue(DangerThresholdProperty, value);
    }

    private const double StartAngle = 135;
    private const double EndAngle = 405;
    private const double Radius = 85;
    private const double CenterX = 100;
    private const double CenterY = 100;

    public CircularGauge()
    {
        InitializeComponent();
        UpdateArcs();
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var gauge = (CircularGauge)d;
        gauge.UpdateArcs();
    }

    private static void OnTitleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var gauge = (CircularGauge)d;
        gauge.TitleTextBlock.Text = (string)e.NewValue;
    }

    private static void OnSubtitleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var gauge = (CircularGauge)d;
        gauge.SubtitleTextBlock.Text = (string)e.NewValue;
    }

    private void UpdateArcs()
    {
        var percentage = Math.Clamp(Value / Maximum, 0, 1);
        var angleRange = EndAngle - StartAngle;
        var valueAngle = StartAngle + percentage * angleRange;

        BackgroundArc.Data = CreateArcGeometry(StartAngle, EndAngle);
        ValueArc.Data = CreateArcGeometry(StartAngle, valueAngle);

        ValueTextBlock.Text = $"{Value:F1}%";
        ValueArc.Stroke = GetStatusColor(percentage * 100);
        ValueTextBlock.Foreground = GetStatusColor(percentage * 100);
    }

    private static PathGeometry CreateArcGeometry(double startAngle, double endAngle)
    {
        var startPoint = GetPointOnCircle(startAngle);
        var endPoint = GetPointOnCircle(endAngle);
        var isLargeArc = endAngle - startAngle > 180;

        var geometry = new PathGeometry();
        var figure = new PathFigure
        {
            StartPoint = startPoint,
            IsFilled = false
        };

        var segment = new ArcSegment
        {
            Point = endPoint,
            Size = new Size(Radius, Radius),
            RotationAngle = 0,
            IsLargeArc = isLargeArc,
            SweepDirection = SweepDirection.Clockwise
        };

        figure.Segments.Add(segment);
        geometry.Figures.Add(figure);

        return geometry;
    }

    private static Point GetPointOnCircle(double angleDegrees)
    {
        var angleRadians = angleDegrees * Math.PI / 180;
        return new Point(
            CenterX + Radius * Math.Cos(angleRadians),
            CenterY + Radius * Math.Sin(angleRadians)
        );
    }

    private Brush GetStatusColor(double value)
    {
        return value switch
        {
            < 70 => (Brush)FindResource("StatusGreen"),
            < 90 => (Brush)FindResource("StatusOrange"),
            _ => (Brush)FindResource("StatusRed")
        };
    }
}
