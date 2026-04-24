using System.Windows.Media;
using CommunityToolkit.Mvvm.ComponentModel;

namespace SentinelMonitor.Models;

public partial class ApplicationInfo : ObservableObject
{
    [ObservableProperty]
    private string _processName = string.Empty;

    [ObservableProperty]
    private string _windowTitle = string.Empty;

    [ObservableProperty]
    private ImageSource? _icon;

    [ObservableProperty]
    private double _cpuUsage;

    [ObservableProperty]
    private double _memoryUsage;

    [ObservableProperty]
    private int _processId;
}
