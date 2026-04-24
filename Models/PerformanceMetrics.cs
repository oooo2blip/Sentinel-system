using CommunityToolkit.Mvvm.ComponentModel;

namespace SentinelMonitor.Models;

public partial class PerformanceMetrics : ObservableObject
{
    [ObservableProperty]
    private double _cpuTotalUsage;

    [ObservableProperty]
    private List<double> _cpuCoreUsages = new();

    [ObservableProperty]
    private double _memoryUsed;

    [ObservableProperty]
    private double _memoryTotal;

    [ObservableProperty]
    private double _memoryUsagePercent;

    [ObservableProperty]
    private double _diskReadSpeed;

    [ObservableProperty]
    private double _diskWriteSpeed;

    [ObservableProperty]
    private double _networkDownloadSpeed;

    [ObservableProperty]
    private double _networkUploadSpeed;

    [ObservableProperty]
    private double _cpuTemperature;

    [ObservableProperty]
    private double _gpuTemperature;
}
