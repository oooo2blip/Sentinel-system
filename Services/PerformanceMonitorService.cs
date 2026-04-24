using System.Diagnostics;
using System.Management;
using CommunityToolkit.Mvvm.ComponentModel;
using LibreHardwareMonitor.Hardware;
using SentinelMonitor.Models;

namespace SentinelMonitor.Services;

public partial class PerformanceMonitorService : ObservableObject, IDisposable
{
    private readonly PerformanceCounter _cpuTotalCounter;
    private readonly List<PerformanceCounter> _cpuCoreCounters = new();
    private readonly PerformanceCounter _memoryAvailableCounter;
    private readonly PerformanceCounter _diskReadCounter;
    private readonly PerformanceCounter _diskWriteCounter;
    private readonly List<PerformanceCounter> _networkDownloadCounters = new();
    private readonly List<PerformanceCounter> _networkUploadCounters = new();
    
    private readonly Computer _computer;
    private ulong _totalMemory;
    private bool _disposed;

    [ObservableProperty]
    private PerformanceMetrics _metrics = new();

    public PerformanceMonitorService()
    {
        _computer = new Computer
        {
            IsCpuEnabled = true,
            IsGpuEnabled = true
        };
        _computer.Open();

        _cpuTotalCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
        
        var category = new PerformanceCounterCategory("Processor");
        var instances = category.GetInstanceNames()
            .Where(name => name != "_Total")
            .OrderBy(name => int.Parse(name));
        
        foreach (var instance in instances)
        {
            _cpuCoreCounters.Add(new PerformanceCounter("Processor", "% Processor Time", instance));
        }

        _memoryAvailableCounter = new PerformanceCounter("Memory", "Available MBytes");
        _totalMemory = GetTotalMemory();

        _diskReadCounter = new PerformanceCounter("PhysicalDisk", "Disk Read Bytes/sec", "_Total");
        _diskWriteCounter = new PerformanceCounter("PhysicalDisk", "Disk Write Bytes/sec", "_Total");

        var networkCategory = new PerformanceCounterCategory("Network Interface");
        var networkInstances = networkCategory.GetInstanceNames()
            .Where(name => !name.Contains("Teredo") && !name.Contains("Loopback"));
        
        foreach (var instance in networkInstances)
        {
            _networkDownloadCounters.Add(new PerformanceCounter("Network Interface", "Bytes Received/sec", instance));
            _networkUploadCounters.Add(new PerformanceCounter("Network Interface", "Bytes Sent/sec", instance));
        }
    }

    private static ulong GetTotalMemory()
    {
        try
        {
            var searcher = new ManagementObjectSearcher("SELECT TotalVisibleMemorySize FROM Win32_OperatingSystem");
            foreach (var obj in searcher.Get())
            {
                return (ulong)obj["TotalVisibleMemorySize"];
            }
        }
        catch
        {
            var gcMemory = GC.GetGCMemoryInfo();
            return (ulong)(gcMemory.TotalAvailableMemoryBytes / 1024);
        }
        return 0;
    }

    public void Update()
    {
        var metrics = new PerformanceMetrics();
        
        metrics.CpuTotalUsage = Math.Round(_cpuTotalCounter.NextValue(), 1);
        
        metrics.CpuCoreUsages = _cpuCoreCounters
            .Select(counter => Math.Round(counter.NextValue(), 1))
            .ToList();

        var availableMemory = _memoryAvailableCounter.NextValue();
        metrics.MemoryTotal = _totalMemory / 1024.0;
        metrics.MemoryUsed = metrics.MemoryTotal - availableMemory / 1024.0;
        metrics.MemoryUsagePercent = metrics.MemoryTotal > 0 
            ? Math.Round((metrics.MemoryUsed / metrics.MemoryTotal) * 100, 1) 
            : 0;

        metrics.DiskReadSpeed = _diskReadCounter.NextValue() / 1024.0 / 1024.0;
        metrics.DiskWriteSpeed = _diskWriteCounter.NextValue() / 1024.0 / 1024.0;

        metrics.NetworkDownloadSpeed = _networkDownloadCounters.Sum(c => c.NextValue()) / 1024.0 / 1024.0;
        metrics.NetworkUploadSpeed = _networkUploadCounters.Sum(c => c.NextValue()) / 1024.0 / 1024.0;

        metrics.CpuTemperature = GetCpuTemperature();
        metrics.GpuTemperature = GetGpuTemperature();

        Metrics = metrics;
    }

    private double GetCpuTemperature()
    {
        try
        {
            foreach (var hardware in _computer.Hardware)
            {
                if (hardware.HardwareType == HardwareType.Cpu)
                {
                    hardware.Update();
                    foreach (var sensor in hardware.Sensors)
                    {
                        if (sensor.SensorType == SensorType.Temperature && sensor.Value.HasValue)
                        {
                            if (sensor.Name.Contains("Package") || sensor.Name.Contains("CPU"))
                            {
                                return Math.Round(sensor.Value.Value, 1);
                            }
                        }
                    }
                }
            }
        }
        catch
        {
            return 0;
        }
        return 0;
    }

    private double GetGpuTemperature()
    {
        try
        {
            foreach (var hardware in _computer.Hardware)
            {
                if (hardware.HardwareType == HardwareType.GpuNvidia || 
                    hardware.HardwareType == HardwareType.GpuAmd ||
                    hardware.HardwareType == HardwareType.GpuIntel)
                {
                    hardware.Update();
                    foreach (var sensor in hardware.Sensors)
                    {
                        if (sensor.SensorType == SensorType.Temperature && sensor.Value.HasValue)
                        {
                            return Math.Round(sensor.Value.Value, 1);
                        }
                    }
                }
            }
        }
        catch
        {
            return 0;
        }
        return 0;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        
        _computer.Close();
        _cpuTotalCounter.Dispose();
        _memoryAvailableCounter.Dispose();
        _diskReadCounter.Dispose();
        _diskWriteCounter.Dispose();
        
        foreach (var counter in _cpuCoreCounters) counter.Dispose();
        foreach (var counter in _networkDownloadCounters) counter.Dispose();
        foreach (var counter in _networkUploadCounters) counter.Dispose();
        
        GC.SuppressFinalize(this);
    }
}
