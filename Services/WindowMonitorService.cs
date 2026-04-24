using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using SentinelMonitor.Models;

namespace SentinelMonitor.Services;

public partial class WindowMonitorService : ObservableObject
{
    private readonly Dictionary<int, PerformanceCounter> _processCpuCounters = new();
    private readonly Dictionary<int, DateTime> _processUpdateTimes = new();

    [ObservableProperty]
    private ObservableCollection<ApplicationInfo> _applications = new();

    [LibraryImport("user32.dll")]
    private static partial bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);

    [LibraryImport("user32.dll")]
    private static partial bool IsWindowVisible(IntPtr hWnd);

    [LibraryImport("user32.dll")]
    private static partial int GetWindowText(IntPtr hWnd, StringBuilder text, int count);

    [LibraryImport("user32.dll")]
    private static partial int GetWindowTextLength(IntPtr hWnd);

    [LibraryImport("user32.dll")]
    private static partial uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    [LibraryImport("user32.dll")]
    private static partial IntPtr GetWindow(IntPtr hWnd, uint uCmd);

    [LibraryImport("user32.dll")]
    private static partial int ShowWindow(IntPtr hWnd, int nCmdShow);

    [LibraryImport("user32.dll")]
    private static partial bool SetForegroundWindow(IntPtr hWnd);

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    private const uint GW_OWNER = 4;
    private const int SW_RESTORE = 9;

    public void Update()
    {
        var windows = GetOpenWindows();
        var updatedApps = new ObservableCollection<ApplicationInfo>();

        foreach (var window in windows)
        {
            try
            {
                var process = Process.GetProcessById(window.ProcessId);
                var appInfo = new ApplicationInfo
                {
                    ProcessId = window.ProcessId,
                    ProcessName = process.ProcessName,
                    WindowTitle = window.Title,
                    Icon = GetProcessIcon(process),
                    CpuUsage = GetProcessCpuUsage(process),
                    MemoryUsage = process.WorkingSet64 / 1024.0 / 1024.0
                };
                updatedApps.Add(appInfo);
            }
            catch
            {
            }
        }

        Applications = updatedApps;
    }

    private List<WindowInfo> GetOpenWindows()
    {
        var windows = new List<WindowInfo>();
        
        EnumWindows((hWnd, lParam) =>
        {
            if (!IsWindowVisible(hWnd))
                return true;

            var titleLength = GetWindowTextLength(hWnd);
            if (titleLength == 0)
                return true;

            var owner = GetWindow(hWnd, GW_OWNER);
            if (owner != IntPtr.Zero)
                return true;

            GetWindowThreadProcessId(hWnd, out uint processId);
            
            var titleBuilder = new StringBuilder(titleLength + 1);
            GetWindowText(hWnd, titleBuilder, titleBuilder.Capacity);

            windows.Add(new WindowInfo
            {
                Handle = hWnd,
                ProcessId = (int)processId,
                Title = titleBuilder.ToString()
            });

            return true;
        }, IntPtr.Zero);

        return windows;
    }

    private double GetProcessCpuUsage(Process process)
    {
        try
        {
            var processId = process.Id;
            
            if (!_processCpuCounters.TryGetValue(processId, out var counter))
            {
                var instanceName = GetProcessInstanceName(processId);
                if (instanceName == null) return 0;
                
                counter = new PerformanceCounter("Process", "% Processor Time", instanceName);
                _processCpuCounters[processId] = counter;
                _processUpdateTimes[processId] = DateTime.Now;
            }

            return Math.Round(counter.NextValue() / Environment.ProcessorCount, 1);
        }
        catch
        {
            return 0;
        }
    }

    private static string? GetProcessInstanceName(int pid)
    {
        var category = new PerformanceCounterCategory("Process");
        var instances = category.GetInstanceNames();

        foreach (var instance in instances)
        {
            try
            {
                using var counter = new PerformanceCounter("Process", "ID Process", instance);
                if ((int)counter.NextValue() == pid)
                {
                    return instance;
                }
            }
            catch
            {
            }
        }
        return null;
    }

    private static ImageSource? GetProcessIcon(Process process)
    {
        try
        {
            var icon = System.Drawing.Icon.ExtractAssociatedIcon(process.MainModule?.FileName ?? process.ProcessName);
            if (icon == null) return null;
            
            return Imaging.CreateBitmapSourceFromHIcon(
                icon.Handle,
                Int32Rect.Empty,
                BitmapSizeOptions.FromEmptyOptions());
        }
        catch
        {
            return null;
        }
    }

    public void ActivateWindow(int processId)
    {
        try
        {
            var process = Process.GetProcessById(processId);
            if (process.MainWindowHandle != IntPtr.Zero)
            {
                ShowWindow(process.MainWindowHandle, SW_RESTORE);
                SetForegroundWindow(process.MainWindowHandle);
            }
        }
        catch
        {
        }
    }

    private class WindowInfo
    {
        public IntPtr Handle { get; set; }
        public int ProcessId { get; set; }
        public string Title { get; set; } = string.Empty;
    }
}
