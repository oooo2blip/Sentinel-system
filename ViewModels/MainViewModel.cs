using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SentinelMonitor.Models;
using SentinelMonitor.Services;

namespace SentinelMonitor.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly PerformanceMonitorService _performanceService;
    private readonly WindowMonitorService _windowService;
    private readonly DispatcherTimer _updateTimer;

    [ObservableProperty]
    private AppSettings _settings = new();

    [ObservableProperty]
    private PerformanceMetrics _metrics = new();

    [ObservableProperty]
    private ObservableCollection<ApplicationInfo> _applications = new();

    [ObservableProperty]
    private bool _isTopmost;

    [ObservableProperty]
    private int _selectedRefreshInterval = 1;

    [ObservableProperty]
    private bool _isSettingsOpen;

    public List<int> RefreshIntervals { get; } = new() { 1, 2, 3, 5, 10 };

    public MainViewModel()
    {
        _performanceService = new PerformanceMonitorService();
        _windowService = new WindowMonitorService();

        _updateTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(Settings.RefreshInterval)
        };
        _updateTimer.Tick += OnUpdateTimerTick;
        _updateTimer.Start();

        IsTopmost = Settings.AlwaysOnTop;
        _selectedRefreshInterval = Settings.RefreshInterval;
    }

    private void OnUpdateTimerTick(object? sender, EventArgs e)
    {
        _performanceService.Update();
        Metrics = _performanceService.Metrics;

        _windowService.Update();
        Applications = _windowService.Applications;
    }

    [RelayCommand]
    private void ToggleTopmost()
    {
        IsTopmost = !IsTopmost;
        Settings.AlwaysOnTop = IsTopmost;
    }

    [RelayCommand]
    private void OpenSettings()
    {
        IsSettingsOpen = true;
    }

    [RelayCommand]
    private void CloseSettings()
    {
        IsSettingsOpen = false;
    }

    [RelayCommand]
    private void ApplyRefreshInterval()
    {
        Settings.RefreshInterval = SelectedRefreshInterval;
        _updateTimer.Interval = TimeSpan.FromSeconds(SelectedRefreshInterval);
    }

    [RelayCommand]
    private void ActivateWindow(ApplicationInfo? app)
    {
        if (app != null)
        {
            _windowService.ActivateWindow(app.ProcessId);
        }
    }

    public void MinimizeToTray()
    {
        if (Settings.MinimizeToTray)
        {
            Application.Current.MainWindow.Hide();
        }
        else
        {
            Application.Current.MainWindow.WindowState = WindowState.Minimized;
        }
    }

    public void ShowWindow()
    {
        Application.Current.MainWindow.Show();
        Application.Current.MainWindow.WindowState = WindowState.Normal;
        Application.Current.MainWindow.Activate();
    }

    public void Exit()
    {
        _updateTimer.Stop();
        _performanceService.Dispose();
        Application.Current.Shutdown();
    }
}
