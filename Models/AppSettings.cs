using CommunityToolkit.Mvvm.ComponentModel;

namespace SentinelMonitor.Models;

public partial class AppSettings : ObservableObject
{
    [ObservableProperty]
    private int _refreshInterval = 1;

    [ObservableProperty]
    private bool _alwaysOnTop = false;

    [ObservableProperty]
    private bool _minimizeToTray = true;

    [ObservableProperty]
    private double _warningThreshold = 70;

    [ObservableProperty]
    private double _dangerThreshold = 90;
}
