using System.Windows;
using System.Windows.Controls;
using SentinelMonitor.Models;
using SentinelMonitor.ViewModels;

namespace SentinelMonitor;

public partial class MainWindow
{
    private MainViewModel ViewModel => (MainViewModel)DataContext;

    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
        
        StateChanged += MainWindow_StateChanged;
        Closing += MainWindow_Closing;
    }

    private void MainWindow_StateChanged(object? sender, EventArgs e)
    {
        if (WindowState == WindowState.Minimized)
        {
            ViewModel.MinimizeToTray();
        }
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        e.Cancel = true;
        ViewModel.MinimizeToTray();
    }

    private void ApplicationItem_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is ApplicationInfo app)
        {
            ViewModel.ActivateWindowCommand.Execute(app);
        }
    }

    private void RefreshInterval_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        ViewModel.ApplyRefreshIntervalCommand.Execute(null);
    }

    private void TrayShow_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.ShowWindow();
    }

    private void TraySettings_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.ShowWindow();
        ViewModel.OpenSettingsCommand.Execute(null);
    }

    private void TrayExit_Click(object sender, RoutedEventArgs e)
    {
        ViewModel.Exit();
    }
}
