using System.Windows;
using System.Windows.Media;

namespace SentinelMonitor.Controls;

public partial class HorizontalProgressBar
{
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(double), typeof(HorizontalProgressBar),
            new PropertyMetadata(0.0, OnValueChanged));

    public static readonly DependencyProperty MaximumProperty =
        DependencyProperty.Register(nameof(Maximum), typeof(double), typeof(HorizontalProgressBar),
            new PropertyMetadata(100.0, OnValueChanged));

    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(HorizontalProgressBar),
            new PropertyMetadata(string.Empty, OnTitleChanged));

    public static readonly DependencyProperty DisplayValueProperty =
        DependencyProperty.Register(nameof(DisplayValue), typeof(string), typeof(HorizontalProgressBar),
            new PropertyMetadata(string.Empty, OnDisplayValueChanged));

    public static readonly DependencyProperty SubtitleProperty =
        DependencyProperty.Register(nameof(Subtitle), typeof(string), typeof(HorizontalProgressBar),
            new PropertyMetadata(string.Empty, OnSubtitleChanged));

    public static readonly DependencyProperty UseGradientProperty =
        DependencyProperty.Register(nameof(UseGradient), typeof(bool), typeof(HorizontalProgressBar),
            new PropertyMetadata(false));

    public static readonly DependencyProperty WarningThresholdProperty =
        DependencyProperty.Register(nameof(WarningThreshold), typeof(double), typeof(HorizontalProgressBar),
            new PropertyMetadata(70.0));

    public static readonly DependencyProperty DangerThresholdProperty =
        DependencyProperty.Register(nameof(DangerThreshold), typeof(double), typeof(HorizontalProgressBar),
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

    public string DisplayValue
    {
        get => (string)GetValue(DisplayValueProperty);
        set => SetValue(DisplayValueProperty, value);
    }

    public string Subtitle
    {
        get => (string)GetValue(SubtitleProperty);
        set => SetValue(SubtitleProperty, value);
    }

    public bool UseGradient
    {
        get => (bool)GetValue(UseGradientProperty);
        set => SetValue(UseGradientProperty, value);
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

    public HorizontalProgressBar()
    {
        InitializeComponent();
        UpdateBar();
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var bar = (HorizontalProgressBar)d;
        bar.UpdateBar();
    }

    private static void OnTitleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var bar = (HorizontalProgressBar)d;
        bar.TitleTextBlock.Text = (string)e.NewValue;
    }

    private static void OnDisplayValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var bar = (HorizontalProgressBar)d;
        bar.ValueTextBlock.Text = (string)e.NewValue;
    }

    private static void OnSubtitleChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var bar = (HorizontalProgressBar)d;
        bar.SubtitleTextBlock.Text = (string)e.NewValue;
    }

    private void UpdateBar()
    {
        var percentage = Math.Clamp(Value / Maximum, 0, 1);
        ValueBar.Width = percentage * ActualWidth;

        if (string.IsNullOrEmpty(DisplayValue))
        {
            ValueTextBlock.Text = $"{Value:F1}%";
        }

        if (!UseGradient)
        {
            ValueBar.Background = GetStatusColor(percentage * 100);
        }

        ValueTextBlock.Foreground = GetStatusColor(percentage * 100);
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

    protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);
        UpdateBar();
    }
}
